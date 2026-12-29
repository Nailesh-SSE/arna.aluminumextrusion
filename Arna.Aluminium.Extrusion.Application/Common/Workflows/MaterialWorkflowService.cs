using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

public sealed class MaterialWorkflowService : IMaterialWorkflowService
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService _statusLookup;
    private readonly IDateTimeProvider _dateTime;

    private readonly IDocumentNumberGenerator? _documentNumbers;

    public MaterialWorkflowService(
        IApplicationDbContext context,
        IStatusLookupService statusLookup,
        IDateTimeProvider dateTime,
        IDocumentNumberGenerator? documentNumbers = null)
    {
        _context = context;
        _statusLookup = statusLookup;
        _dateTime = dateTime;
        _documentNumbers = documentNumbers;
    }

    public async Task<Result> ReserveAvailableStockWithSplitAsync(
        int reservationId,
        int? requestedReservePieces,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _context.MaterialReservation.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reservationId && !r.IsDelete, cancellationToken);

        if (reservation == null)
            return Result.Failure("Material reservation not found.");

        if (requestedReservePieces.HasValue && requestedReservePieces.Value <= 0)
            return Result.Failure("Requested reserve pieces must be greater than zero.");

        var handler = new AutoAllocateMaterialReservationCommandHandler(_context, _documentNumbers, _dateTime);
        return await handler.Handle(
            new AutoAllocateMaterialReservationCommand(reservation.MaterialRequestItemId, reservation.BranchId, reservation.PlantId, userId)
            {
                RequestedReservePieces = requestedReservePieces
            },
            cancellationToken);
    }

    public async Task<Result> ValidateMaterialRequestSubmissionAsync(
        int materialRequestId,
        CancellationToken cancellationToken = default)
    {
        var mr = await _context.MaterialRequest.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == materialRequestId && !r.IsDelete, cancellationToken);

        if (mr == null)
            return Result.Failure("Material Request not found.");

        var reservedStatusId = await _statusLookup.GetStatusIdAsync(
            mr.BranchId, StatusConstants.Groups.MaterialReservation, StatusConstants.Codes.Reserved, cancellationToken);

        var mrItems = await _context.MaterialRequestItem.AsNoTracking()
            .Where(i => i.MaterialRequestId == mr.Id && !i.IsDelete && i.IsActive)
            .Select(i => new { i.Id, Required = i.RequestedQuantity ?? i.RequestedWeight ?? 0m })
            .ToListAsync(cancellationToken);

        if (mrItems.Count == 0)
            return Result.Failure("Material request contains no line items.");

        var mrItemIds = mrItems.Select(i => i.Id).ToList();
        var totalReserved = await _context.MaterialReservation.AsNoTracking()
            .Where(r => !r.IsDelete && r.IsActive
                        && mrItemIds.Contains(r.MaterialRequestItemId)
                        && (!reservedStatusId.HasValue || r.StatusId == reservedStatusId.Value))
            .SumAsync(r => (decimal?)r.ReservedQuantity, cancellationToken) ?? 0m;

        if (totalReserved <= 0m)
        {
            return Result.Failure(
                $"Cannot submit Material Request '{mr.RequestNo}': no stock has been reserved for this order. Please reserve available stock in Material Reservation before submitting the request.");
        }

        decimal totalRequired = mrItems.Sum(i => i.Required);
        if (totalReserved < totalRequired)
        {
            decimal shortage = totalRequired - totalReserved;
            return Result.Failure(
                $"Cannot approve Material Request '{mr.RequestNo}'. Reserved stock ({totalReserved:N1}) is less than required ({totalRequired:N1}). Shortage of {shortage:N1} must be reserved in Material Reservation before approval.");
        }

        return Result.Success();
    }

    public async Task<Result> PostMaterialIssueWithSplitAsync(
        int materialIssueId,
        IReadOnlyList<MaterialIssueLineAdjustment> lineAdjustments,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var handler = new PostMaterialIssueCommandHandler(_context, _documentNumbers);
        return await handler.PostAsync(new PostMaterialIssueCommand(materialIssueId, userId),
            lineAdjustments, _dateTime.UtcNow, cancellationToken);
    }

    public async Task<Result> ReleaseReservationsOnDeactivateAsync(
        int? reservationId,
        int? materialRequestId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var now = _dateTime.UtcNow;
        var actor = userId > 0 ? userId : 1;

        var mrItemIds = materialRequestId.HasValue
            ? await _context.MaterialRequestItem.AsNoTracking()
                .Where(i => i.MaterialRequestId == materialRequestId.Value && !i.IsDelete)
                .Select(i => i.Id)
                .ToListAsync(cancellationToken)
            : new List<int>();

        var reservations = await _context.MaterialReservation
            .Where(r => !r.IsDelete &&
                        ((reservationId.HasValue && r.Id == reservationId.Value) ||
                         (mrItemIds.Count > 0 && mrItemIds.Contains(r.MaterialRequestItemId))))
            .ToListAsync(cancellationToken);

        foreach (var res in reservations)
        {
            if (res.ReservedQuantity > 0)
            {
                var itemId = await _context.MaterialRequestItem.AsNoTracking()
                    .Where(i => i.Id == res.MaterialRequestItemId)
                    .Select(i => i.ItemId)
                    .FirstOrDefaultAsync(cancellationToken);

                var stock = await _context.StockBalance.FirstOrDefaultAsync(s =>
                    s.BranchId == res.BranchId &&
                    s.PlantId == res.PlantId &&
                    s.ItemId == itemId &&
                    s.WarehouseId == res.WarehouseId &&
                    !s.IsDelete, cancellationToken);

                if (stock != null)
                {
                    stock.ReservedQuantity = Math.Max(0m, stock.ReservedQuantity - res.ReservedQuantity);
                    stock.UpdatedBy = actor;
                    stock.UpdatedOn = now;
                }
            }
        }

        return Result.Success();
    }
}
