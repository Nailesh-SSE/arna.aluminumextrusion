using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;

public record AutoAllocateMaterialReservationCommand(int MaterialRequestItemId, int BranchId = 0, int PlantId = 0, int UserId = 1) : IRequest<Result>
{
    public int? RequestedReservePieces { get; init; }
}

public class AutoAllocateMaterialReservationCommandHandler : IRequestHandler<AutoAllocateMaterialReservationCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    private readonly IDateTimeProvider? _clock;

    public AutoAllocateMaterialReservationCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null, IDateTimeProvider? clock = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
        _clock = clock;
    }

    public async Task<Result> Handle(AutoAllocateMaterialReservationCommand request, CancellationToken cancellationToken)
    {
        if (request.RequestedReservePieces <= 0 || request.UserId <= 0)
            return Result.Failure("A valid operator and positive reservation quantity are required.");

        try
        {
            return await _context.ExecuteInTransactionAsync(async ct =>
            {
                var requestItem = await _context.MaterialRequestItem
                    .FirstOrDefaultAsync(m => m.Id == request.MaterialRequestItemId && !m.IsDelete && m.IsActive, ct);

                if (requestItem == null)
                    return Result.Failure("Material request line item not found.");

                var parentRequest = await _context.MaterialRequest
                    .FirstOrDefaultAsync(r => r.Id == requestItem.MaterialRequestId && !r.IsDelete, ct);

                if (parentRequest == null || !parentRequest.IsActive || parentRequest.PlantId <= 0 ||
                    (request.BranchId > 0 && request.BranchId != parentRequest.BranchId) ||
                    (request.PlantId > 0 && request.PlantId != parentRequest.PlantId))
                    return Result.Failure("Invalid material request scope.");

                int branchId = parentRequest.BranchId;
                int plantId = parentRequest.PlantId;

                // Resolve RESERVED and PENDING statuses first
                var reservedStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.MaterialReservation && s.StatusCode == StatusConstants.Codes.Reserved && !s.IsDelete && s.IsActive && (s.BranchId == branchId || s.BranchId == 1))
                    .OrderByDescending(s => s.BranchId == branchId)
                    .FirstOrDefaultAsync(ct);
                if (reservedStatus == null)
                    return Result.Failure($"Status '{StatusConstants.Groups.MaterialReservation}/{StatusConstants.Codes.Reserved}' is missing in StatusMaster.");
                int reservedStatusId = reservedStatus.Id;

                var pendingReservationStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.MaterialReservation && s.StatusCode == StatusConstants.Codes.Pending && !s.IsDelete && (s.BranchId == branchId || s.BranchId == 1))
                    .OrderByDescending(s => s.BranchId == branchId)
                    .FirstOrDefaultAsync(ct);

                // Sum ONLY actually RESERVED rows (never count PENDING or CANCELLED rows as reserved)
                var reservedSum = await _context.MaterialReservation.AsNoTracking()
                    .Where(r => r.MaterialRequestItemId == requestItem.Id && r.StatusId == reservedStatusId && !r.IsDelete && r.IsActive)
                    .SumAsync(r => (decimal?)r.ReservedQuantity, ct) ?? 0m;

                decimal requestedQuantity = requestItem.RequestedQuantity ?? requestItem.RequestedWeight ?? 0m;
                var postedQuantity = await PostedMaterialQuery.ForRequest(_context, branchId, plantId, parentRequest.Id)
                    .Where(line => line.MaterialRequestItemId == requestItem.Id)
                    .SumAsync(line => (decimal?)line.IssuedQuantity, ct) ?? 0m;
                decimal needed = Math.Max(0m, requestedQuantity - reservedSum - postedQuantity);

                if (needed <= 0)
                    return Result.Failure("This request line item is already fully reserved.");

                var activeLotStatusIds = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == "LOT_STATUS" && s.StatusCode == "ACTIVE" && !s.IsDelete && s.IsActive)
                    .Select(s => s.Id)
                    .ToListAsync(ct);

                var eligibleLotIds = _context.RawMaterialLot.AsNoTracking()
                    .Where(l => l.BranchId == branchId && l.PlantId == plantId && l.ItemId == requestItem.ItemId &&
                                (!requestItem.AlloyId.HasValue || l.AlloyId == requestItem.AlloyId) &&
                                !l.IsDelete && l.IsActive && activeLotStatusIds.Contains(l.StatusId))
                    .Select(l => l.Id);

                // Check available stock balances in plant (excluding quarantined/held/returned/scrapped lots)
                var availableStocks = await _context.StockBalance
                    .Where(s => s.BranchId == branchId
                                && (plantId <= 0 || s.PlantId == plantId)
                                && s.ItemId == requestItem.ItemId && s.UomId == requestItem.UomId
                                && !s.IsDelete && s.IsActive
                                && ((!s.RawMaterialLotId.HasValue && !requestItem.AlloyId.HasValue) ||
                                    (s.RawMaterialLotId.HasValue && eligibleLotIds.Contains(s.RawMaterialLotId.Value)))
                                && (s.Quantity - s.ReservedQuantity) > 0)
                    .AsTracking().OrderByDescending(s => s.Quantity - s.ReservedQuantity).ThenBy(s => s.Id)
                    .ToListAsync(ct);

                decimal totalAvailable = availableStocks.Sum(s => s.Quantity - s.ReservedQuantity);

                if (totalAvailable <= 0)
                {
                    return Result.Failure("Insufficient warehouse stock to allocate. Available: 0.0.");
                }

                decimal quantityToAllocate = Math.Min(request.RequestedReservePieces ?? needed, Math.Min(needed, totalAvailable));
                decimal remainingShortage = Math.Max(0m, needed - quantityToAllocate);
                int actor = request.UserId;
                var nowUtc = _clock?.UtcNow ?? DateTime.UtcNow;

                decimal remainingToReserve = quantityToAllocate;

                // Reuse existing PENDING placeholder row for this request item if present
                var existingPendingPlaceholders = pendingReservationStatus != null
                    ? await _context.MaterialReservation
                        .Where(r => r.MaterialRequestItemId == requestItem.Id && r.StatusId == pendingReservationStatus.Id && !r.IsDelete)
                        .ToListAsync(ct)
                    : new List<Domain.Entities.Core.MaterialReservation>();

                bool reusedFirstPlaceholder = false;
                foreach (var stock in availableStocks)
                {
                    if (remainingToReserve <= 0) break;

                    decimal available = stock.Quantity - stock.ReservedQuantity;
                    decimal quantityToReserve = Math.Min(remainingToReserve, available);
                    decimal? reserveWeight = requestItem.RequestedWeight.HasValue
                        ? Math.Round(requestItem.RequestedWeight.Value * quantityToReserve / requestedQuantity, 2) : null;

                    stock.ReservedQuantity += quantityToReserve;
                    stock.UpdatedBy = actor;
                    stock.UpdatedOn = nowUtc;

                    if (!reusedFirstPlaceholder && existingPendingPlaceholders.Count > 0)
                    {
                        var placeholder = existingPendingPlaceholders[0];
                        placeholder.BranchId = branchId;
                        placeholder.PlantId = plantId > 0 ? plantId : stock.PlantId;
                        placeholder.RawMaterialLotId = stock.RawMaterialLotId;
                        placeholder.WarehouseId = stock.WarehouseId;
                        placeholder.ReservedQuantity = quantityToReserve;
                        placeholder.ReservedWeightKg = reserveWeight;
                        placeholder.StatusId = reservedStatusId;
                        placeholder.IsActive = true;
                        placeholder.UpdatedBy = actor;
                        placeholder.UpdatedOn = nowUtc;
                        reusedFirstPlaceholder = true;
                    }
                    else
                    {
                        _context.MaterialReservation.Add(new Domain.Entities.Core.MaterialReservation
                        {
                            BranchId = branchId,
                            PlantId = plantId > 0 ? plantId : stock.PlantId,
                            MaterialRequestItemId = requestItem.Id,
                            RawMaterialLotId = stock.RawMaterialLotId,
                            WarehouseId = stock.WarehouseId,
                            ReservedQuantity = quantityToReserve,
                            ReservedWeightKg = reserveWeight,
                            StatusId = reservedStatusId,
                            IsActive = true,
                            IsDelete = false,
                            CreatedBy = actor,
                            CreatedOn = nowUtc,
                            UpdatedBy = actor,
                            UpdatedOn = nowUtc
                        });
                    }

                    remainingToReserve -= quantityToReserve;
                }

                // Remove any extra unused PENDING placeholders for this line
                for (int i = reusedFirstPlaceholder ? 1 : 0; i < existingPendingPlaceholders.Count; i++)
                {
                    existingPendingPlaceholders[i].IsDelete = true;
                    existingPendingPlaceholders[i].IsActive = false;
                    existingPendingPlaceholders[i].UpdatedBy = actor;
                    existingPendingPlaceholders[i].UpdatedOn = nowUtc;
                }

                // If stock was only partially available (e.g. 70 of 100), split MaterialRequest & MaterialReservation cleanly
                if (remainingShortage > 0)
                {
                    decimal? originalWeight = requestItem.RequestedWeight;
                    decimal ratio = requestedQuantity > 0 ? (requestedQuantity - remainingShortage) / requestedQuantity : 1m;

                    requestItem.RequestedQuantity = requestedQuantity - remainingShortage;
                    if (originalWeight.HasValue)
                    {
                        requestItem.RequestedWeight = Math.Round(originalWeight.Value * ratio, 2);
                    }
                    requestItem.UpdatedBy = actor;
                    requestItem.UpdatedOn = nowUtc;

                    var pendingMrStatus = await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.StatusGroup == StatusConstants.Groups.MaterialRequest && (s.StatusCode == StatusConstants.Codes.Pending || s.StatusCode == StatusConstants.Codes.Draft) && !s.IsDelete && (s.BranchId == branchId || s.BranchId == 1))
                        .OrderByDescending(s => s.StatusCode == StatusConstants.Codes.Pending)
                        .ThenByDescending(s => s.BranchId == branchId)
                        .FirstOrDefaultAsync(ct);

                    string splitRequestNumber;
                    if (_docNoGenerator != null)
                    {
                        splitRequestNumber = await _docNoGenerator.NextAsync(branchId, parentRequest.PlantId, "MRQ", nowUtc.ToString("yyyyMM"), 4, ct);
                    }
                    else
                    {
                        int mrCount = await _context.MaterialRequest.AsNoTracking().CountAsync(m => m.BranchId == branchId, ct);
                        splitRequestNumber = $"MRQ-{nowUtc:yyyyMM}-{(mrCount + 1):D4}";
                    }
                    var splitRequest = new Domain.Entities.Core.MaterialRequest
                    {
                        BranchId = branchId,
                        PlantId = parentRequest.PlantId,
                        RequestNo = splitRequestNumber,
                        ProductionOrderId = parentRequest.ProductionOrderId,
                        RequestedByUserId = actor,
                        RequestDate = nowUtc.Date,
                        StatusId = pendingMrStatus?.Id ?? parentRequest.StatusId,
                        Remarks = $"Pending split balance from {parentRequest.RequestNo} (shortage: {remainingShortage:N2})",
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = nowUtc,
                        UpdatedBy = actor,
                        UpdatedOn = nowUtc
                    };
                    _context.MaterialRequest.Add(splitRequest);
                    await _context.SaveChangesAsync(ct);

                    var splitItem = new MaterialRequestItem
                    {
                        MaterialRequestId = splitRequest.Id,
                        LineNo = 1,
                        ProductionOrderItemId = requestItem.ProductionOrderItemId,
                        BillOfMaterialItemId = requestItem.BillOfMaterialItemId,
                        ItemId = requestItem.ItemId,
                        AlloyId = requestItem.AlloyId,
                        RequestedQuantity = remainingShortage,
                        RequestedWeight = originalWeight.HasValue ? Math.Max(0m, originalWeight.Value - (requestItem.RequestedWeight ?? 0m)) : null,
                        UomId = requestItem.UomId,
                        Remarks = $"Split pending balance from {parentRequest.RequestNo}",
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = nowUtc,
                        UpdatedBy = actor,
                        UpdatedOn = nowUtc
                    };
                    _context.MaterialRequestItem.Add(splitItem);
                    await _context.SaveChangesAsync(ct);

                    _context.MaterialReservation.Add(new Domain.Entities.Core.MaterialReservation
                    {
                        BranchId = branchId,
                        PlantId = parentRequest.PlantId,
                        MaterialRequestItemId = splitItem.Id,
                        RawMaterialLotId = null,
                        WarehouseId = availableStocks.First().WarehouseId,
                        ReservedQuantity = 0m,
                        ReservedWeightKg = null,
                        StatusId = pendingReservationStatus?.Id ?? reservedStatusId,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = nowUtc,
                        UpdatedBy = actor,
                        UpdatedOn = nowUtc
                    });
                }

                string resultMessage = remainingShortage > 0
                    ? $"Partially reserved {quantityToAllocate:N2} from available stock; remaining {remainingShortage:N2} split into Pending."
                    : $"Successfully reserved {quantityToAllocate:N2} units from warehouse stock.";

                // Auto-Approval Bridge: Check if parent Material Request is now 100% reserved!
                var allReqItems = await _context.MaterialRequestItem
                    .Where(m => m.MaterialRequestId == parentRequest.Id && !m.IsDelete && m.IsActive)
                    .ToListAsync(ct);

                var allReqItemIds = allReqItems.Select(i => i.Id).ToList();

                var otherReservedTotal = await _context.MaterialReservation.AsNoTracking()
                    .Where(r => allReqItemIds.Contains(r.MaterialRequestItemId) && r.MaterialRequestItemId != requestItem.Id && r.StatusId == reservedStatusId && !r.IsDelete && r.IsActive)
                    .SumAsync(r => (decimal?)r.ReservedQuantity, ct) ?? 0m;

                // Grand total reserved includes existing reservations on other items + full reserved on this item
                decimal grandReserved = otherReservedTotal + (reservedSum + quantityToAllocate);
                decimal grandRequired = allReqItems.Sum(i => i.RequestedQuantity ?? i.RequestedWeight ?? 0m);

                if (grandReserved >= grandRequired && grandRequired > 0)
                {
                    var approvedStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.BranchId == branchId && s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED" && !s.IsDelete && s.IsActive, ct)
                        ?? await _context.StatusMaster.AsNoTracking()
                            .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED" && !s.IsDelete && s.IsActive, ct);
                    if (approvedStatus != null && parentRequest.StatusId != approvedStatus.Id)
                    {
                        parentRequest.StatusId = approvedStatus.Id;
                        parentRequest.UpdatedBy = actor;
                        parentRequest.UpdatedOn = nowUtc;
                        resultMessage = $"Successfully reserved {quantityToAllocate:N2} units. Indent '{parentRequest.RequestNo}' is now 100% reserved and automatically APPROVED for Material Issue.";
                    }
                }

                await _context.SaveChangesAsync(ct);
                return Result.Success(resultMessage);
            }, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("Stock balance was updated by another user. Please refresh and try reserving again.");
        }
    }
}
