using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;

public record DispatchInwardReturnCommand(DispatchInwardReturnDto Dto) : IRequest<Result>;

public class DispatchInwardReturnCommandHandler : IRequestHandler<DispatchInwardReturnCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DispatchInwardReturnCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DispatchInwardReturnCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.InwardReturn
            .FirstOrDefaultAsync(r => r.Id == dto.Id && r.BranchId == dto.BranchId && !r.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Inward Return not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.StatusId && !s.IsDelete, cancellationToken);
        if (currentStatus == null || currentStatus.StatusCode != "APPROVED")
            return Result.Failure($"Only APPROVED returns can be dispatched. Current status: {currentStatus?.StatusName}.");

        var dispatchedStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == entity.BranchId && s.StatusGroup == "INWARD_RETURN" && s.StatusCode == "DISPATCHED" && !s.IsDelete, cancellationToken);
        if (dispatchedStatus == null)
            return Result.Failure("INWARD_RETURN / DISPATCHED status not found.");

        var actor = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var now = DateTime.UtcNow;

        // If any return item references a previously existing RawMaterialLot, mark that lot RETURNED and reduce any remaining stock
        var returnItems = await _context.InwardReturnItem
            .Where(i => i.InwardReturnId == entity.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        var lotIds = returnItems.Where(i => i.RawMaterialLotId.HasValue).Select(i => i.RawMaterialLotId!.Value).Distinct().ToList();
        if (lotIds.Count > 0)
        {
            var returnedLotStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.BranchId == entity.BranchId && s.StatusGroup == "LOT_STATUS" && s.StatusCode == "RETURNED" && !s.IsDelete, cancellationToken);

            var lots = await _context.RawMaterialLot
                .Where(l => lotIds.Contains(l.Id) && !l.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var rItem in returnItems.Where(i => i.RawMaterialLotId.HasValue))
            {
                var lot = lots.FirstOrDefault(l => l.Id == rItem.RawMaterialLotId!.Value);
                if (lot != null)
                {
                    lot.CurrentPieces = Math.Max(0m, lot.CurrentPieces - rItem.ReturnQuantity);
                    lot.CurrentWeightKg = Math.Max(0m, lot.CurrentWeightKg - (rItem.ReturnWeightKg ?? 0m));
                    if (returnedLotStatus != null && lot.CurrentPieces <= 0m)
                        lot.StatusId = returnedLotStatus.Id;
                    lot.UpdatedBy = actor;
                    lot.UpdatedOn = now;

                    var sb = await _context.StockBalance
                        .FirstOrDefaultAsync(s => s.RawMaterialLotId == lot.Id && !s.IsDelete && s.IsActive, cancellationToken);
                    if (sb != null)
                    {
                        sb.Quantity = Math.Max(0m, sb.Quantity - rItem.ReturnQuantity);
                        if (sb.WeightKg.HasValue && rItem.ReturnWeightKg.HasValue)
                            sb.WeightKg = Math.Max(0m, sb.WeightKg.Value - rItem.ReturnWeightKg.Value);
                        sb.LastMovementDate = now;
                        sb.UpdatedBy = actor;
                        sb.UpdatedOn = now;
                    }
                }
            }
        }

        entity.StatusId = dispatchedStatus.Id;
        entity.DispatchedDate = dto.DispatchedDate;
        entity.VehicleNumber = dto.VehicleNumber?.Trim();
        entity.GatePassNo = dto.GatePassNo?.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Remarks))
            entity.Remarks = dto.Remarks.Trim();
        entity.UpdatedBy = actor;
        entity.UpdatedOn = now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success($"Inward Return {entity.ReturnNo} marked as DISPATCHED.");
    }
}
