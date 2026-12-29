using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Queries;

public record GetMaterialRequestByIdQuery(int Id) : IRequest<MaterialRequestDto?>;

public class GetMaterialRequestByIdQueryHandler : IRequestHandler<GetMaterialRequestByIdQuery, MaterialRequestDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetMaterialRequestByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<MaterialRequestDto?> Handle(GetMaterialRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var m = await _context.MaterialRequest.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete, cancellationToken);

        if (m == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == m.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == m.PlantId, cancellationToken);
        var po = m.ProductionOrderId.HasValue ? await _context.ProductionOrder.AsNoTracking().FirstOrDefaultAsync(x => x.Id == m.ProductionOrderId.Value, cancellationToken) : null;
        var u = m.RequestedByUserId > 0 ? await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == m.RequestedByUserId, cancellationToken) : null;
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(s => s.Id == m.StatusId, cancellationToken);

        var req = new MaterialRequestDto
        {
            Id = m.Id,
            BranchId = m.BranchId,
            BranchName = comp?.Name ?? string.Empty,
            PlantId = m.PlantId,
            PlantCode = pl?.PlantCode ?? string.Empty,
            PlantName = pl?.PlantName ?? string.Empty,
            RequestNo = m.RequestNo,
            ProductionOrderId = m.ProductionOrderId,
            ProductionOrderNo = po?.ProductionOrderNo ?? string.Empty,
            RequestedByUserId = m.RequestedByUserId,
            RequestedByUserName = u?.UserName ?? string.Empty,
            RequestDate = m.RequestDate,
            StatusId = m.StatusId,
            StatusCode = st?.StatusCode ?? string.Empty,
            StatusName = st?.StatusName ?? string.Empty,
            Remarks = m.Remarks,
            IsActive = m.IsActive,
            CreatedOn = m.CreatedOn
        };

        var items = await _context.MaterialRequestItem.AsNoTracking()
            .Where(i => i.MaterialRequestId == req.Id && !i.IsDelete && i.IsActive)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
        {
            if (_guardService != null)
            {
                var cap = await _guardService.GetMaterialRequestCapabilityAsync(req.Id, cancellationToken);
                req.CanEdit = cap.CanEdit;
                req.CanDelete = cap.CanDelete;
                req.CanToggleActive = cap.CanToggleActive;
                req.ActionLockReason = cap.ActionLockReason;
            }
            return req;
        }

        var itemProductIds = items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemProductIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var alloyIds = items.Where(i => i.AlloyId.HasValue).Select(i => i.AlloyId!.Value).Distinct().ToList();
        var alloys = await _context.Alloy.AsNoTracking()
            .Where(a => alloyIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var uomIds = items.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var processIds = items.Where(i => i.RequiredByProcessId.HasValue).Select(i => i.RequiredByProcessId!.Value).Distinct().ToList();
        var processes = await _context.ProcessMaster.AsNoTracking()
            .Where(p => processIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        req.Items = items.Select(i =>
        {
            itemMasters.TryGetValue(i.ItemId, out var itm);
            alloys.TryGetValue(i.AlloyId ?? 0, out var a);
            uoms.TryGetValue(i.UomId, out var uom);
            processes.TryGetValue(i.RequiredByProcessId ?? 0, out var p);

            return new MaterialRequestItemDto
            {
                Id = i.Id,
                MaterialRequestId = i.MaterialRequestId,
                LineNo = i.LineNo,
                ProductionOrderItemId = i.ProductionOrderItemId,
                BillOfMaterialItemId = i.BillOfMaterialItemId,
                ItemId = i.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                AlloyId = i.AlloyId,
                AlloyCode = a?.AlloyCode ?? string.Empty,
                RequestedQuantity = i.RequestedQuantity,
                UomId = i.UomId,
                UomCode = uom?.UomCode ?? string.Empty,
                RequestedWeight = i.RequestedWeight,
                RequiredByProcessId = i.RequiredByProcessId,
                RequiredByProcessName = p?.ProcessName ?? string.Empty,
                RequiredByDate = i.RequiredByDate,
                Priority = i.Priority,
                Remarks = i.Remarks,
                IsActive = i.IsActive,
                CreatedOn = i.CreatedOn
            };
        }).ToList();

        if (_guardService != null)
        {
            var cap = await _guardService.GetMaterialRequestCapabilityAsync(req.Id, cancellationToken);
            req.CanEdit = cap.CanEdit;
            req.CanDelete = cap.CanDelete;
            req.CanToggleActive = cap.CanToggleActive;
            req.ActionLockReason = cap.ActionLockReason;
        }

        return req;
    }
}
