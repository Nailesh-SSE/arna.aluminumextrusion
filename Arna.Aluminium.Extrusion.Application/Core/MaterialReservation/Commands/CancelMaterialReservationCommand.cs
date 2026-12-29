using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;

public record CancelMaterialReservationCommand(int Id, int UserId = 1) : IRequest<Result>;

public class CancelMaterialReservationCommandHandler : IRequestHandler<CancelMaterialReservationCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CancelMaterialReservationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(CancelMaterialReservationCommand request, CancellationToken cancellationToken)
    {
        var res = await _context.MaterialReservation
            .FirstOrDefaultAsync(r => r.Id == request.Id && !r.IsDelete, cancellationToken);

        if (res == null)
            return Result.Failure("Material reservation not found.");

        if (!res.IsActive)
            return Result.Failure("Material reservation is already inactive or cancelled.");

        var fulfilledStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "FULFILLED" && !s.IsDelete, cancellationToken);
        if (fulfilledStatus != null && res.StatusId == fulfilledStatus.Id)
            return Result.Failure("Cannot cancel a reservation that has already been fulfilled and issued to production.");

        var reqItem = await _context.MaterialRequestItem.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == res.MaterialRequestItemId && !m.IsDelete, cancellationToken);

        if (reqItem != null)
        {
            var parentReq = await _context.MaterialRequest
                .FirstOrDefaultAsync(m => m.Id == reqItem.MaterialRequestId && !m.IsDelete, cancellationToken);

            if (parentReq != null)
            {
                var approvedReqStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED" && !s.IsDelete, cancellationToken);
                if (approvedReqStatus != null && parentReq.StatusId == approvedReqStatus.Id)
                {
                    // Revert parent request from APPROVED back to SUBMITTED since stock is being released
                    var submittedReqStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "SUBMITTED" && !s.IsDelete && s.IsActive, cancellationToken);
                    if (submittedReqStatus != null)
                    {
                        parentReq.StatusId = submittedReqStatus.Id;
                        parentReq.UpdatedBy = request.UserId > 0 ? request.UserId : 1;
                        parentReq.UpdatedOn = DateTime.Now;
                    }
                }
            }
        }

        var cancelStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive, cancellationToken);

        if (cancelStatus != null)
            res.StatusId = cancelStatus.Id;

        res.IsActive = false;
        res.UpdatedBy = request.UserId > 0 ? request.UserId : 1;
        res.UpdatedOn = DateTime.Now;

        // Release the reserved quantity in StockBalance
        if (reqItem != null)
        {
            var stockQuery = _context.StockBalance
                .Where(s => s.BranchId == res.BranchId &&
                            s.PlantId == res.PlantId &&
                            s.WarehouseId == res.WarehouseId &&
                            s.ItemId == reqItem.ItemId &&
                            !s.IsDelete && s.IsActive);

            if (res.RawMaterialLotId.HasValue)
                stockQuery = stockQuery.Where(s => s.RawMaterialLotId == res.RawMaterialLotId.Value);

            var stock = await stockQuery.FirstOrDefaultAsync(cancellationToken);
            if (stock != null)
            {
                stock.ReservedQuantity = Math.Max(0, stock.ReservedQuantity - res.ReservedQuantity);
                stock.UpdatedBy = res.UpdatedBy ?? 1;
                stock.UpdatedOn = DateTime.Now;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Material reservation cancelled and reserved stock released successfully.");
    }
}

