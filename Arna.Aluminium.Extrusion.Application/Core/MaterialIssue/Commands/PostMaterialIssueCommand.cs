using MaterialIssueEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.MaterialIssue;
using Reservation = Arna.Aluminium.Extrusion.Domain.Entities.Core.MaterialReservation;
using InventoryBalance = Arna.Aluminium.Extrusion.Domain.Entities.Core.StockBalance;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public record PostMaterialIssueCommand(int Id, int UserId = 1) : IRequest<Result>;

public class PostMaterialIssueCommandHandler : IRequestHandler<PostMaterialIssueCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public PostMaterialIssueCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public Task<Result> Handle(PostMaterialIssueCommand request, CancellationToken cancellationToken)
        => PostAsync(request, Array.Empty<MaterialIssueLineAdjustment>(), DateTime.UtcNow, cancellationToken);

    internal async Task<Result> PostAsync(PostMaterialIssueCommand request,
        IReadOnlyList<MaterialIssueLineAdjustment> adjustments, DateTime now, CancellationToken cancellationToken)
    {
        try
        {
            return await _context.ExecuteInTransactionAsync(async ct =>
            {
                var issue = await _context.MaterialIssue
                    .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, ct);

                if (issue == null || !issue.IsActive || request.UserId <= 0)
                    return Result.Failure("Material issue not found.");

                var currentStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == issue.StatusId && !s.IsDelete, ct);

                if (currentStatus != null && (currentStatus.StatusCode == "COMPLETED" || currentStatus.StatusCode == "ISSUED"))
                    return Result.Failure("This material issue has already been posted.");

                var completedStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.BranchId == issue.BranchId && s.StatusGroup == "MATERIAL_ISSUE" &&
                        (s.StatusCode == "ISSUED" || s.StatusCode == "COMPLETED") && !s.IsDelete && s.IsActive)
                    .OrderByDescending(s => s.StatusCode == "ISSUED")
                    .FirstOrDefaultAsync(ct);
                if (completedStatus == null)
                    return Result.Failure("Material issue posting status is missing.");

                var items = await _context.MaterialIssueItem.AsNoTracking()
                    .Where(i => i.MaterialIssueId == issue.Id && !i.IsDelete && i.IsActive)
                    .ToListAsync(ct);

                if (!items.Any())
                    return Result.Failure("No active items found in material issue to post.");

                var adjustmentCheck = ApplyLineAdjustments(items, adjustments);
                if (!adjustmentCheck.IsSuccess) return adjustmentCheck;

                var reservations = new List<Reservation>();
                var issuedTotals = new Dictionary<int, decimal>();
                if (issue.MaterialRequestId is > 0)
                {
                    var parent = await _context.MaterialRequest.AsNoTracking().AnyAsync(r =>
                        r.Id == issue.MaterialRequestId && r.BranchId == issue.BranchId && r.PlantId == issue.PlantId &&
                        !r.IsDelete && r.IsActive, ct);
                    if (!parent) return Result.Failure("Invalid material request for this plant.");

                    var lines = await _context.MaterialRequestItem.AsNoTracking()
                        .Where(r => r.MaterialRequestId == issue.MaterialRequestId && r.IsActive && !r.IsDelete)
                        .Select(r => new { r.Id, r.ItemId, r.UomId, r.RequestedQuantity })
                        .ToListAsync(ct);
                    foreach (var item in items)
                    {
                        var matches = lines.Where(r => r.ItemId == item.ItemId && r.UomId == item.UomId &&
                            (!item.MaterialRequestItemId.HasValue || r.Id == item.MaterialRequestItemId)).ToList();
                        if (matches.Count != 1) return Result.Failure("Select a matching material request line.");
                        item.MaterialRequestItemId = matches[0].Id;
                    }

                    issuedTotals = await PostedMaterialQuery.ForRequest(
                            _context, issue.BranchId, issue.PlantId, issue.MaterialRequestId.Value, excludedIssueId: issue.Id)
                        .GroupBy(line => line.MaterialRequestItemId!.Value)
                        .Select(group => new { RequestItemId = group.Key, Quantity = group.Sum(line => line.IssuedQuantity) })
                        .ToDictionaryAsync(total => total.RequestItemId, total => total.Quantity, ct);
                    foreach (var item in items)
                    {
                        var key = item.MaterialRequestItemId!.Value;
                        issuedTotals[key] = issuedTotals.GetValueOrDefault(key) + item.IssuedQuantity;
                    }
                    if (lines.Any(r => r.RequestedQuantity.HasValue && issuedTotals.GetValueOrDefault(r.Id) > r.RequestedQuantity))
                        return Result.Failure("Issued quantity exceeds the outstanding request.");

                    var ids = lines.Select(r => r.Id).ToList();
                    reservations = await _context.MaterialReservation
                        .Where(r => ids.Contains(r.MaterialRequestItemId) && r.BranchId == issue.BranchId &&
                            r.PlantId == issue.PlantId && r.IsActive && !r.IsDelete && r.ReservedQuantity > 0 &&
                            _context.StatusMaster.AsNoTracking().Any(s => s.Id == r.StatusId && s.IsActive && !s.IsDelete &&
                                s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "RESERVED"))
                        .AsTracking().OrderBy(r => r.Id).ToListAsync(ct);
                }

                var consumption = new Dictionary<int, decimal>();
                var reservationCheck = PlanReservationConsumption(items, reservations, consumption);
                if (!reservationCheck.IsSuccess) return reservationCheck;

                var balances = new Dictionary<int, InventoryBalance>();
                var stockCheck = await ValidateStockAsync(issue, items, reservations.Count > 0, balances, ct);
                if (!stockCheck.IsSuccess) return stockCheck;

                var tracked = await _context.MaterialIssueItem
                    .Where(i => i.MaterialIssueId == issue.Id && i.IsActive && !i.IsDelete)
                    .ToDictionaryAsync(i => i.Id, ct);
                if (!items.Select(item => item.Id).ToHashSet().SetEquals(tracked.Keys))
                    return Result.Failure("Issue lines changed. Refresh and retry.");

                await DeductStockAsync(items, tracked, balances, reservations.Count > 0, issue.BranchId,
                    request.UserId, now, ct);

                issue.StatusId = completedStatus.Id;
                issue.UpdatedBy = request.UserId;
                issue.UpdatedOn = now;

                if (issue.MaterialRequestId is > 0)
                {
                    await UpdateRequestAsync(issue, items, issuedTotals, request.UserId, now, ct);
                    await ConsumeReservationsAsync(reservations, consumption, issue.BranchId, request.UserId, now, ct);
                }

                await _context.SaveChangesAsync(ct);

                if (issue.ProductionOrderId.HasValue && issue.ProductionOrderId.Value > 0)
                    await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(_context, issue.ProductionOrderId.Value, request.UserId, ct, _docNoGenerator);

                return Result.Success("Material issue posted successfully. Stock and lots updated.");
            }, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("Stock changed during posting. Refresh and retry.");
        }

    }

    private static Result ApplyLineAdjustments(
        List<MaterialIssueItem> items, IReadOnlyList<MaterialIssueLineAdjustment> adjustments)
    {
        var byId = items.ToDictionary(i => i.Id);
        var adjusted = new HashSet<int>();
        foreach (var change in adjustments)
        {
            if (!adjusted.Add(change.MaterialIssueItemId) || !byId.TryGetValue(change.MaterialIssueItemId, out var line))
                return Result.Failure("Unknown or duplicate material issue line.");
            if (change.IssuedPieces != line.IssuedQuantity && line.IssuedWeightKg.HasValue && !change.IssuedWeightKg.HasValue)
                return Result.Failure("Enter the actual weight for the adjusted quantity.");
            line.IssuedQuantity = change.IssuedPieces;
            line.IssuedWeightKg = change.IssuedWeightKg ?? line.IssuedWeightKg;
            line.RawMaterialLotId = change.RawMaterialLotId ?? line.RawMaterialLotId;
            line.WarehouseLocationId = change.WarehouseLocationId ?? line.WarehouseLocationId;
        }

        if (items.Any(i => i.IssuedQuantity <= 0 || i.IssuedWeightKg <= 0))
            return Result.Failure("Issued quantities and supplied weights must be positive.");
        return Result.Success();
    }

    private static Result PlanReservationConsumption(
        List<MaterialIssueItem> items, List<Reservation> reservations, Dictionary<int, decimal> consumption)
    {
        foreach (var item in items)
        {
            var unallocatedQuantity = item.IssuedQuantity;
            foreach (var row in reservations.Where(r => r.MaterialRequestItemId == item.MaterialRequestItemId &&
                r.WarehouseId == item.WarehouseId && r.RawMaterialLotId == item.RawMaterialLotId))
            {
                var used = consumption.GetValueOrDefault(row.Id);
                var quantityToConsume = Math.Min(unallocatedQuantity, row.ReservedQuantity - used);
                consumption[row.Id] = used + quantityToConsume;
                unallocatedQuantity -= quantityToConsume;
                if (unallocatedQuantity == 0) break;
            }
            if (unallocatedQuantity > 0 && reservations.Count > 0)
                return Result.Failure("Issue exceeds the matching reservation.");
        }
        return Result.Success();
    }

    private async Task<Result> ValidateStockAsync(
        MaterialIssueEntity issue, List<MaterialIssueItem> items, bool usesReservations,
        Dictionary<int, InventoryBalance> balances, CancellationToken cancellationToken)
    {
        // Group requirements by Warehouse, Item, and Lot to prevent intra-transaction overdraw
        var groupedRequirements = items
            .GroupBy(i => new { i.WarehouseId, i.ItemId, i.RawMaterialLotId, i.WarehouseLocationId, i.UomId })
            .Select(g => new
            {
                g.Key.WarehouseId,
                g.Key.ItemId,
                g.Key.WarehouseLocationId,
                g.Key.UomId,
                g.Key.RawMaterialLotId,
                TotalQuantity = g.Sum(x => x.IssuedQuantity),
                TotalWeightKg = g.Sum(x => x.IssuedWeightKg ?? 0m)
            })
            .ToList();

        // Validate aggregated stock and lot availability before performing deductions
        foreach (var requirement in groupedRequirements)
        {
            var candidates = await _context.StockBalance
                .Where(s => s.BranchId == issue.BranchId && s.PlantId == issue.PlantId &&
                    s.WarehouseId == requirement.WarehouseId && s.ItemId == requirement.ItemId &&
                    s.RawMaterialLotId == requirement.RawMaterialLotId && s.UomId == requirement.UomId &&
                    s.WarehouseLocationId == requirement.WarehouseLocationId && !s.IsDelete && s.IsActive)
                .Take(2).ToListAsync(cancellationToken);
            if (candidates.Count != 1)
                return Result.Failure("Stock not found or ambiguous for this item, lot, location and unit.");

            var stock = candidates[0];
            balances.Add(stock.Id, stock);
            if (requirement.TotalWeightKg > 0 && (!stock.WeightKg.HasValue || stock.WeightKg.Value < requirement.TotalWeightKg))
                return Result.Failure("Insufficient stock weight.");

            decimal reservedForThisIndent = !usesReservations ? 0m : requirement.TotalQuantity;
            if (reservedForThisIndent > stock.ReservedQuantity)
                return Result.Failure("Stock reservation is no longer available.");

            // Available quantity protects other orders' reservations while crediting this order's reservation
            decimal otherOrdersReserved = Math.Max(0m, stock.ReservedQuantity - reservedForThisIndent);
            decimal availableQty = stock.Quantity - otherOrdersReserved;

            if (availableQty < requirement.TotalQuantity)
                return Result.Failure($"Insufficient stock for item ID {requirement.ItemId}. Required: {requirement.TotalQuantity}, Available: {availableQty}.");

            if (requirement.RawMaterialLotId.HasValue)
            {
                var lot = await _context.RawMaterialLot
                    .FirstOrDefaultAsync(l => l.Id == requirement.RawMaterialLotId.Value && l.BranchId == issue.BranchId && l.PlantId == issue.PlantId && l.ItemId == requirement.ItemId && !l.IsDelete && l.IsActive, cancellationToken);
                if (lot == null)
                    return Result.Failure($"Lot ID {requirement.RawMaterialLotId.Value} not found or inactive.");

                var lotStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == lot.StatusId && !s.IsDelete, cancellationToken);
                if (lotStatus != null && (lotStatus.StatusCode == "HOLD" || lotStatus.StatusCode == "RETURNED" || lotStatus.StatusCode == "SCRAPPED" || (lotStatus.StatusGroup == "LOT_STATUS" && lotStatus.StatusCode != "ACTIVE")))
                    return Result.Failure($"Lot '{lot.LotNumber}' cannot be issued because its status is '{lotStatus.StatusName}'. Only ACTIVE QA-approved lots can be issued.");

                var lotItems = items.Where(i => i.RawMaterialLotId == lot.Id);
                if (lot.CurrentWeightKg < lotItems.Sum(i => i.IssuedWeightKg ?? 0m))
                    return Result.Failure("Insufficient lot weight.");
                if (lot.CurrentPieces < lotItems.Sum(i => i.IssuedQuantity))
                    return Result.Failure($"Insufficient lot quantity for lot '{lot.LotNumber}'. Required: {requirement.TotalQuantity}, Available: {lot.CurrentPieces}.");
            }
        }
        return Result.Success();
    }

    private async Task DeductStockAsync(
        List<MaterialIssueItem> items, Dictionary<int, MaterialIssueItem> tracked,
        Dictionary<int, InventoryBalance> balances, bool usesReservations,
        int branchId, int userId, DateTime now, CancellationToken cancellationToken)
    {
        var consumedStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == branchId && s.StatusGroup == "LOT_STATUS" && s.StatusCode == "CONSUMED" && !s.IsDelete && s.IsActive, cancellationToken)
            ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusCode == "CONSUMED" && !s.IsDelete && s.IsActive, cancellationToken);

        foreach (var item in items)
        {
            var persisted = tracked[item.Id];
            persisted.MaterialRequestItemId = item.MaterialRequestItemId;
            persisted.IssuedQuantity = item.IssuedQuantity;
            persisted.IssuedWeightKg = item.IssuedWeightKg;
            persisted.RawMaterialLotId = item.RawMaterialLotId;
            persisted.WarehouseLocationId = item.WarehouseLocationId;
            persisted.UpdatedBy = userId;
            persisted.UpdatedOn = now;

            var stock = balances.Values.Single(s => s.ItemId == item.ItemId && s.UomId == item.UomId &&
                s.WarehouseId == item.WarehouseId && s.RawMaterialLotId == item.RawMaterialLotId &&
                s.WarehouseLocationId == item.WarehouseLocationId);
            stock.Quantity -= item.IssuedQuantity;
            if (usesReservations)
                stock.ReservedQuantity -= item.IssuedQuantity;
            if (item.IssuedWeightKg.HasValue && stock.WeightKg.HasValue)
                stock.WeightKg = Math.Max(0, stock.WeightKg.Value - item.IssuedWeightKg.Value);

            stock.LastMovementDate = now;
            stock.UpdatedBy = userId;
            stock.UpdatedOn = now;

            // Deduct lot if specified
            if (item.RawMaterialLotId.HasValue)
            {
                var lot = await _context.RawMaterialLot
                    .FirstOrDefaultAsync(l => l.Id == item.RawMaterialLotId.Value && !l.IsDelete, cancellationToken);

                if (lot != null)
                {
                    lot.CurrentPieces = Math.Max(0, lot.CurrentPieces - item.IssuedQuantity);
                    if (item.IssuedWeightKg.HasValue)
                        lot.CurrentWeightKg = Math.Max(0, lot.CurrentWeightKg - item.IssuedWeightKg.Value);

                    if (lot.CurrentPieces <= 0 && consumedStatus != null)
                        lot.StatusId = consumedStatus.Id;

                    lot.UpdatedBy = userId;
                    lot.UpdatedOn = now;
                }
            }
        }
    }

    private async Task UpdateRequestAsync(
        MaterialIssueEntity issue, List<MaterialIssueItem> items, Dictionary<int, decimal> issuedTotals,
        int userId, DateTime now, CancellationToken cancellationToken)
    {
        var materialRequest = await _context.MaterialRequest.SingleAsync(
            request => request.Id == issue.MaterialRequestId && !request.IsDelete, cancellationToken);

        var requestItems = await _context.MaterialRequestItem.AsNoTracking()
            .Where(line => line.MaterialRequestId == materialRequest.Id && !line.IsDelete && line.RequestedQuantity > 0)
            .ToListAsync(cancellationToken);

        var remainingRequestItems = requestItems
            .Select(line => (Item: line, Remaining: line.RequestedQuantity.GetValueOrDefault() - issuedTotals.GetValueOrDefault(line.Id)))
            .Where(line => line.Remaining > 0)
            .ToList();

        bool requestFullyIssued = remainingRequestItems.Count == 0;
        var targetRequestStatusCode = requestFullyIssued ? "COMPLETED" : "PARTIALLY_ISSUED";
        var requestTargetStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == targetRequestStatusCode && !s.IsDelete && s.IsActive && (s.BranchId == issue.BranchId || s.BranchId == 1))
            .OrderByDescending(s => s.BranchId == issue.BranchId)
            .FirstOrDefaultAsync(cancellationToken);

        if (requestTargetStatus == null && !requestFullyIssued)
        {
            requestTargetStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED" && !s.IsDelete && s.IsActive && (s.BranchId == issue.BranchId || s.BranchId == 1))
                .OrderByDescending(s => s.BranchId == issue.BranchId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (requestTargetStatus != null)
        {
            materialRequest.StatusId = requestTargetStatus.Id;
            materialRequest.UpdatedBy = userId;
            materialRequest.UpdatedOn = now;
        }

        if (requestFullyIssued) return;
        await CreateRemainingIssueAsync(issue, items, remainingRequestItems, userId, now, cancellationToken);
    }

    private async Task CreateRemainingIssueAsync(
        MaterialIssueEntity issue, List<MaterialIssueItem> items,
        List<(MaterialRequestItem Item, decimal Remaining)> remainingRequestItems,
        int actor, DateTime nowUtc, CancellationToken cancellationToken)
    {
        var pendingIssueStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "MATERIAL_ISSUE" && (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT") && !s.IsDelete && (s.BranchId == issue.BranchId || s.BranchId == 1))
            .OrderByDescending(s => s.StatusCode == "PENDING")
            .ThenByDescending(s => s.BranchId == issue.BranchId)
            .FirstOrDefaultAsync(cancellationToken);
        if (pendingIssueStatus == null) return;

        string remainingIssueNumber;
        if (_docNoGenerator != null)
        {
            remainingIssueNumber = await _docNoGenerator.NextAsync(issue.BranchId, issue.PlantId, "MI", nowUtc.ToString("yyyyMMdd"), 4, cancellationToken);
        }
        else
        {
            int issueCount = await _context.MaterialIssue.AsNoTracking().CountAsync(m => m.BranchId == issue.BranchId && m.PlantId == issue.PlantId, cancellationToken);
            remainingIssueNumber = $"MI-{nowUtc:yyyyMMdd}-{issueCount + 1:D4}";
        }
        var remainingIssue = new Domain.Entities.Core.MaterialIssue
        {
            BranchId = issue.BranchId,
            PlantId = issue.PlantId,
            IssueNo = remainingIssueNumber,
            MaterialRequestId = issue.MaterialRequestId,
            ProductionOrderId = issue.ProductionOrderId,
            IssuedByUserId = actor,
            IssueDateTime = nowUtc,
            StatusId = pendingIssueStatus.Id,
            Remarks = $"Auto-generated remaining balance from {issue.IssueNo}",
            IsActive = true,
            IsDelete = false,
            CreatedBy = actor,
            CreatedOn = nowUtc,
            UpdatedBy = actor,
            UpdatedOn = nowUtc
        };
        _context.MaterialIssue.Add(remainingIssue);
        await _context.SaveChangesAsync(cancellationToken);

        int line = 1;
        foreach (var remainingLine in remainingRequestItems)
        {
            var sourceItem = items.FirstOrDefault(x => x.MaterialRequestItemId == remainingLine.Item.Id) ?? items.First();
            decimal? proportionalWeight = null;
            if (remainingLine.Item.RequestedWeight.HasValue && remainingLine.Item.RequestedQuantity.HasValue && remainingLine.Item.RequestedQuantity.Value > 0)
            {
                proportionalWeight = Math.Round(remainingLine.Item.RequestedWeight.Value * (remainingLine.Remaining / remainingLine.Item.RequestedQuantity.Value), 2);
            }
            else if (sourceItem.IssuedWeightKg.HasValue && sourceItem.IssuedQuantity > 0)
            {
                proportionalWeight = Math.Round(sourceItem.IssuedWeightKg.Value * (remainingLine.Remaining / sourceItem.IssuedQuantity), 2);
            }

            _context.MaterialIssueItem.Add(new Domain.Entities.Core.MaterialIssueItem
            {
                MaterialIssueId = remainingIssue.Id,
                LineNo = line++,
                MaterialRequestItemId = remainingLine.Item.Id,
                ItemId = remainingLine.Item.ItemId,
                WarehouseId = sourceItem.WarehouseId,
                WarehouseLocationId = sourceItem.WarehouseLocationId,
                RawMaterialLotId = sourceItem.RawMaterialLotId,
                IssuedQuantity = remainingLine.Remaining,
                IssuedWeightKg = proportionalWeight,
                UomId = remainingLine.Item.UomId,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actor,
                CreatedOn = nowUtc,
                UpdatedBy = actor,
                UpdatedOn = nowUtc
            });
        }
    }

    private async Task ConsumeReservationsAsync(
        List<Reservation> reservations, Dictionary<int, decimal> consumption,
        int branchId, int userId, DateTime now, CancellationToken cancellationToken)
    {
        if (reservations.Count == 0) return;
        var fulfilledId = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "FULFILLED" &&
                s.BranchId == branchId && !s.IsDelete && s.IsActive)
            .Select(s => (int?)s.Id).FirstOrDefaultAsync(cancellationToken);
        foreach (var row in reservations)
        {
            var used = consumption.GetValueOrDefault(row.Id);
            if (used <= 0) continue;
            var remaining = row.ReservedQuantity - used;
            if (row.ReservedWeightKg.HasValue)
                row.ReservedWeightKg = Math.Round(row.ReservedWeightKg.Value * remaining / row.ReservedQuantity, 2);
            row.ReservedQuantity = remaining;
            if (remaining == 0)
            {
                if (fulfilledId.HasValue) row.StatusId = fulfilledId.Value;
                row.IsActive = false;
            }
            row.UpdatedBy = userId;
            row.UpdatedOn = now;
        }
    }
}
