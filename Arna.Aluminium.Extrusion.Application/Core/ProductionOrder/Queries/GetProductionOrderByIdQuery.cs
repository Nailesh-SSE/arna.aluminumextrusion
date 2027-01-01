using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;

public record GetProductionOrderByIdQuery(int Id) : IRequest<ProductionOrderDto?>;

public class GetProductionOrderByIdQueryHandler : IRequestHandler<GetProductionOrderByIdQuery, ProductionOrderDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetProductionOrderByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<ProductionOrderDto?> Handle(GetProductionOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var p = await _context.ProductionOrder.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete, cancellationToken);

        if (p == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == p.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(x => x.Id == p.PlantId, cancellationToken);
        var so = p.SalesOrderId.HasValue ? await _context.SalesOrder.AsNoTracking().FirstOrDefaultAsync(x => x.Id == p.SalesOrderId.Value, cancellationToken) : null;
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(s => s.Id == p.StatusId, cancellationToken);
        var u = p.ReleasedByUserId.HasValue ? await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == p.ReleasedByUserId.Value, cancellationToken) : null;

        var opTimings = await (from op in _context.ProductionOperation.AsNoTracking()
                               join poi in _context.ProductionOrderItem.AsNoTracking() on op.ProductionOrderItemId equals poi.Id
                               where poi.ProductionOrderId == p.Id && !op.IsDelete && op.IsActive && !poi.IsDelete
                               select new { op.ActualStart, op.ActualEnd })
            .ToListAsync(cancellationToken);

        DateTime? actStart = opTimings.Any(o => o.ActualStart.HasValue) ? opTimings.Where(o => o.ActualStart.HasValue).Min(o => o.ActualStart!.Value) : null;
        DateTime? actFinish = opTimings.Count > 0 && opTimings.All(o => o.ActualEnd.HasValue) ? opTimings.Max(o => o.ActualEnd!.Value) : null;
        string? schedStatus = actFinish.HasValue && p.PlannedFinishDateTime.HasValue
            ? (actFinish.Value > p.PlannedFinishDateTime.Value ? "COMPLETED_LATE" : (actFinish.Value < p.PlannedFinishDateTime.Value ? "COMPLETED_EARLY" : "ON_TIME"))
            : (actStart.HasValue && p.PlannedStartDateTime.HasValue
                ? (actStart.Value < p.PlannedStartDateTime.Value ? "EARLY_START" : (actStart.Value > p.PlannedStartDateTime.Value ? "LATE_START" : "ON_TIME"))
                : null);

        var order = new ProductionOrderDto
        {
            Id = p.Id,
            BranchId = p.BranchId,
            BranchName = comp?.Name ?? string.Empty,
            PlantId = p.PlantId,
            PlantCode = pl?.PlantCode ?? string.Empty,
            PlantName = pl?.PlantName ?? string.Empty,
            ProductionOrderNo = p.ProductionOrderNo,
            SalesOrderId = p.SalesOrderId,
            SalesOrderNo = so?.OrderNo ?? string.Empty,
            OrderType = p.OrderType,
            PlannedStartDateTime = p.PlannedStartDateTime,
            PlannedFinishDateTime = p.PlannedFinishDateTime,
            ActualStartDateTime = actStart,
            ActualFinishDateTime = actFinish,
            ScheduleStatus = schedStatus,
            StatusId = p.StatusId,
            StatusCode = st?.StatusCode ?? string.Empty,
            StatusName = st?.StatusName ?? string.Empty,
            ReleasedByUserId = p.ReleasedByUserId,
            ReleasedByUserName = u?.UserName ?? string.Empty,
            ReleasedOn = p.ReleasedOn,
            Remarks = p.Remarks,
            IsActive = p.IsActive,
            CreatedOn = p.CreatedOn
        };

        var items = await _context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete && i.IsActive)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
        {
            if (_guardService != null)
            {
                var cap = await _guardService.GetProductionOrderCapabilityAsync(order.Id, cancellationToken);
                order.CanEdit = cap.CanEdit;
                order.CanDelete = cap.CanDelete;
                order.CanToggleActive = cap.CanToggleActive;
                order.ActionLockReason = cap.ActionLockReason;
            }
            return order;
        }

        var itemIds = items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var profileIds = items.Where(i => i.ProfileId.HasValue).Select(i => i.ProfileId!.Value).Distinct().ToList();
        var profiles = await _context.ProfileMaster.AsNoTracking()
            .Where(pr => profileIds.Contains(pr.Id))
            .ToDictionaryAsync(pr => pr.Id, cancellationToken);

        var alloyIds = items.Where(i => i.AlloyId.HasValue).Select(i => i.AlloyId!.Value).Distinct().ToList();
        var alloys = await _context.Alloy.AsNoTracking()
            .Where(a => alloyIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var temperIds = items.Where(i => i.TemperId.HasValue).Select(i => i.TemperId!.Value).Distinct().ToList();
        var tempers = await _context.Temper.AsNoTracking()
            .Where(t => temperIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

        var uomIds = items.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var bomIds = items.Where(i => i.BOMId.HasValue).Select(i => i.BOMId!.Value).Distinct().ToList();
        var boms = await _context.BillOfMaterial.AsNoTracking()
            .Where(b => bomIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, cancellationToken);

        var routeIds = items.Where(i => i.ProcessRouteId > 0).Select(i => i.ProcessRouteId).Distinct().ToList();
        var routes = await _context.ProcessRouteMaster.AsNoTracking()
            .Where(r => routeIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, cancellationToken);

        var reviewIds = items.Where(i => i.TechnicalFeasibilityReviewId.HasValue).Select(i => i.TechnicalFeasibilityReviewId!.Value).Distinct().ToList();
        var reviews = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(r => reviewIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, cancellationToken);

        var dieIds = items.Where(i => i.DieId.HasValue).Select(i => i.DieId!.Value).Distinct().ToList();
        var dies = await _context.DieMaster.AsNoTracking()
            .Where(d => dieIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        var finishIds = items.Where(i => i.FinishMasterId.HasValue).Select(i => i.FinishMasterId!.Value).Distinct().ToList();
        var finishes = await _context.FinishMaster.AsNoTracking()
            .Where(f => finishIds.Contains(f.Id))
            .ToDictionaryAsync(f => f.Id, cancellationToken);

        order.Items = items.Select(i =>
        {
            itemMasters.TryGetValue(i.ItemId, out var itm);
            profiles.TryGetValue(i.ProfileId ?? 0, out var pr);
            alloys.TryGetValue(i.AlloyId ?? 0, out var a);
            tempers.TryGetValue(i.TemperId ?? 0, out var t);
            uoms.TryGetValue(i.UomId, out var uom);
            boms.TryGetValue(i.BOMId ?? 0, out var bom);
            routes.TryGetValue(i.ProcessRouteId, out var r);
            reviews.TryGetValue(i.TechnicalFeasibilityReviewId ?? 0, out var tfr);
            dies.TryGetValue(i.DieId ?? 0, out var d);
            finishes.TryGetValue(i.FinishMasterId ?? 0, out var f);

            return new ProductionOrderItemDto
            {
                Id = i.Id,
                ProductionOrderId = i.ProductionOrderId,
                LineNo = i.LineNo,
                SalesOrderItemId = i.SalesOrderItemId,
                ItemId = i.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                ProfileId = i.ProfileId,
                ProfileCode = pr?.ProfileCode ?? string.Empty,
                ProfileDescription = pr?.ProfileName ?? string.Empty,
                AlloyId = i.AlloyId,
                AlloyCode = a?.AlloyCode ?? string.Empty,
                TemperId = i.TemperId,
                TemperCode = t?.TemperCode ?? string.Empty,
                RequiredLengthMm = i.RequiredLengthMm,
                PlannedQuantity = i.PlannedQuantity,
                UomId = i.UomId,
                UomCode = uom?.UomCode ?? string.Empty,
                Remarks = i.Remarks,
                DrawingRevision = i.DrawingRevision,
                ProfileRevisionNo = i.ProfileRevisionNo,
                BOMId = i.BOMId,
                BOMNo = bom?.BOMCode ?? string.Empty,
                ProcessRouteId = i.ProcessRouteId,
                ProcessRouteName = r?.RouteName ?? string.Empty,
                TechnicalFeasibilityReviewId = i.TechnicalFeasibilityReviewId,
                TechnicalReviewNo = tfr?.ReviewNo ?? string.Empty,
                DieId = i.DieId,
                DieCode = d?.DieCode ?? string.Empty,
                FinishMasterId = i.FinishMasterId,
                FinishCode = f?.FinishCode ?? string.Empty,
                IsActive = i.IsActive,
                CreatedOn = i.CreatedOn
            };
        }).ToList();

        if (_guardService != null)
        {
            var cap = await _guardService.GetProductionOrderCapabilityAsync(order.Id, cancellationToken);
            order.CanEdit = cap.CanEdit;
            order.CanDelete = cap.CanDelete;
            order.CanToggleActive = cap.CanToggleActive;
            order.ActionLockReason = cap.ActionLockReason;
        }

        return order;
    }
}
