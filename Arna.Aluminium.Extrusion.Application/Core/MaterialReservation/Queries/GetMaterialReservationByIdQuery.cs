using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;

public record GetMaterialReservationByIdQuery(int Id) : IRequest<MaterialReservationDto?>;

public class GetMaterialReservationByIdQueryHandler : IRequestHandler<GetMaterialReservationByIdQuery, MaterialReservationDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetMaterialReservationByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<MaterialReservationDto?> Handle(GetMaterialReservationByIdQuery request, CancellationToken cancellationToken)
    {
        var r = await _context.MaterialReservation.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete, cancellationToken);

        if (r == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == r.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == r.PlantId, cancellationToken);
        var mri = await _context.MaterialRequestItem.AsNoTracking().FirstOrDefaultAsync(i => i.Id == r.MaterialRequestItemId, cancellationToken);
        var mr = mri != null ? await _context.MaterialRequest.AsNoTracking().FirstOrDefaultAsync(x => x.Id == mri.MaterialRequestId, cancellationToken) : null;
        var po = (mr != null && mr.ProductionOrderId.HasValue) ? await _context.ProductionOrder.AsNoTracking().FirstOrDefaultAsync(x => x.Id == mr.ProductionOrderId.Value, cancellationToken) : null;
        var itm = mri != null ? await _context.ItemMaster.AsNoTracking().FirstOrDefaultAsync(it => it.Id == mri.ItemId, cancellationToken) : null;
        var lot = r.RawMaterialLotId.HasValue ? await _context.RawMaterialLot.AsNoTracking().FirstOrDefaultAsync(l => l.Id == r.RawMaterialLotId.Value, cancellationToken) : null;
        var wh = r.WarehouseId > 0 ? await _context.Warehouse.AsNoTracking().FirstOrDefaultAsync(w => w.Id == r.WarehouseId, cancellationToken) : null;
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(s => s.Id == r.StatusId, cancellationToken);

        var dto = new MaterialReservationDto
        {
            Id = r.Id,
            BranchId = r.BranchId,
            BranchName = comp?.Name ?? string.Empty,
            PlantId = r.PlantId,
            PlantCode = pl?.PlantCode ?? string.Empty,
            PlantName = pl?.PlantName ?? string.Empty,
            MaterialRequestItemId = r.MaterialRequestItemId,
            MaterialRequestId = mr?.Id ?? 0,
            RequestNo = mr?.RequestNo ?? string.Empty,
            ProductionOrderId = po?.Id,
            ProductionOrderNo = po?.ProductionOrderNo ?? string.Empty,
            ItemId = itm?.Id ?? 0,
            ItemCode = itm?.ItemCode ?? string.Empty,
            ItemName = itm?.ItemName ?? string.Empty,
            RawMaterialLotId = r.RawMaterialLotId,
            LotNumber = lot?.LotNumber ?? string.Empty,
            HeatNumber = lot?.HeatNumber ?? string.Empty,
            WarehouseId = r.WarehouseId,
            WarehouseCode = wh?.WarehouseCode ?? string.Empty,
            WarehouseName = wh?.WarehouseName ?? string.Empty,
            ReservedQuantity = r.ReservedQuantity,
            ReservedWeightKg = r.ReservedWeightKg,
            StatusId = r.StatusId,
            StatusCode = st?.StatusCode ?? string.Empty,
            StatusName = st?.StatusName ?? string.Empty,
            IsActive = r.IsActive,
            CreatedBy = r.CreatedBy,
            CreatedOn = r.CreatedOn
        };

        if (_guardService != null)
        {
            var cap = await _guardService.GetMaterialReservationCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
