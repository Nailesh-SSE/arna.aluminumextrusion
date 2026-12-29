using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Queries;

public record GetMaterialIssueByIdQuery(int Id) : IRequest<MaterialIssueDto?>;

public class GetMaterialIssueByIdQueryHandler : IRequestHandler<GetMaterialIssueByIdQuery, MaterialIssueDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetMaterialIssueByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<MaterialIssueDto?> Handle(GetMaterialIssueByIdQuery request, CancellationToken cancellationToken)
    {
        var m = await _context.MaterialIssue.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete, cancellationToken);

        if (m == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == m.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == m.PlantId, cancellationToken);
        var mr = m.MaterialRequestId.HasValue ? await _context.MaterialRequest.AsNoTracking().FirstOrDefaultAsync(x => x.Id == m.MaterialRequestId.Value, cancellationToken) : null;
        var po = m.ProductionOrderId.HasValue ? await _context.ProductionOrder.AsNoTracking().FirstOrDefaultAsync(x => x.Id == m.ProductionOrderId.Value, cancellationToken) : null;
        var u = m.IssuedByUserId > 0 ? await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == m.IssuedByUserId, cancellationToken) : null;
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(s => s.Id == m.StatusId, cancellationToken);

        var issue = new MaterialIssueDto
        {
            Id = m.Id,
            BranchId = m.BranchId,
            BranchName = comp?.Name ?? string.Empty,
            PlantId = m.PlantId,
            PlantCode = pl?.PlantCode ?? string.Empty,
            PlantName = pl?.PlantName ?? string.Empty,
            IssueNo = m.IssueNo,
            MaterialRequestId = m.MaterialRequestId,
            MaterialRequestNo = mr?.RequestNo ?? string.Empty,
            ProductionOrderId = m.ProductionOrderId,
            ProductionOrderNo = po?.ProductionOrderNo ?? string.Empty,
            IssuedByUserId = m.IssuedByUserId,
            IssuedByUserName = u?.UserName ?? string.Empty,
            IssueDateTime = m.IssueDateTime,
            StatusId = m.StatusId,
            StatusCode = st?.StatusCode ?? string.Empty,
            StatusName = st?.StatusName ?? string.Empty,
            Remarks = m.Remarks,
            IsActive = m.IsActive,
            CreatedOn = m.CreatedOn
        };

        var items = await _context.MaterialIssueItem.AsNoTracking()
            .Where(i => i.MaterialIssueId == issue.Id && !i.IsDelete && i.IsActive)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
        {
            if (_guardService != null)
            {
                var cap = await _guardService.GetMaterialIssueCapabilityAsync(issue.Id, cancellationToken);
                issue.CanEdit = cap.CanEdit;
                issue.CanDelete = cap.CanDelete;
                issue.CanToggleActive = cap.CanToggleActive;
                issue.ActionLockReason = cap.ActionLockReason;
            }
            return issue;
        }

        var itemProductIds = items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemProductIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var uomIds = items.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var warehouseIds = items.Where(i => i.WarehouseId > 0).Select(i => i.WarehouseId).Distinct().ToList();
        var warehouses = await _context.Warehouse.AsNoTracking()
            .Where(w => warehouseIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, cancellationToken);

        var locIds = items.Where(i => i.WarehouseLocationId.HasValue).Select(i => i.WarehouseLocationId!.Value).Distinct().ToList();
        var locations = await _context.WarehouseLocation.AsNoTracking()
            .Where(l => locIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, cancellationToken);

        var lotIds = items.Where(i => i.RawMaterialLotId.HasValue).Select(i => i.RawMaterialLotId!.Value).Distinct().ToList();
        var lots = await _context.RawMaterialLot.AsNoTracking()
            .Where(l => lotIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, cancellationToken);

        issue.Items = items.Select(i =>
        {
            itemMasters.TryGetValue(i.ItemId, out var itm);
            uoms.TryGetValue(i.UomId, out var uom);
            warehouses.TryGetValue(i.WarehouseId, out var w);
            locations.TryGetValue(i.WarehouseLocationId ?? 0, out var loc);
            lots.TryGetValue(i.RawMaterialLotId ?? 0, out var lot);

            return new MaterialIssueItemDto
            {
                Id = i.Id,
                MaterialIssueId = i.MaterialIssueId,
                LineNo = i.LineNo,
                MaterialRequestItemId = i.MaterialRequestItemId,
                ItemId = i.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                RawMaterialLotId = i.RawMaterialLotId,
                LotNumber = lot?.LotNumber ?? string.Empty,
                HeatNumber = lot?.HeatNumber ?? string.Empty,
                WarehouseId = i.WarehouseId,
                WarehouseName = w?.WarehouseName ?? string.Empty,
                WarehouseLocationId = i.WarehouseLocationId,
                WarehouseLocationCode = loc?.LocationCode ?? string.Empty,
                IssuedQuantity = i.IssuedQuantity,
                IssuedWeightKg = i.IssuedWeightKg,
                UomId = i.UomId,
                UomCode = uom?.UomCode ?? string.Empty,
                Remarks = i.Remarks,
                IsActive = i.IsActive,
                CreatedOn = i.CreatedOn
            };
        }).ToList();

        if (_guardService != null)
        {
            var cap = await _guardService.GetMaterialIssueCapabilityAsync(issue.Id, cancellationToken);
            issue.CanEdit = cap.CanEdit;
            issue.CanDelete = cap.CanDelete;
            issue.CanToggleActive = cap.CanToggleActive;
            issue.ActionLockReason = cap.ActionLockReason;
        }

        return issue;
    }
}
