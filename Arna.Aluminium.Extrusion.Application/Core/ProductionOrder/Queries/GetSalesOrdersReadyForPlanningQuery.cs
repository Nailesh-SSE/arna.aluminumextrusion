using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;

public record GetSalesOrdersReadyForPlanningQuery(int BranchId = 0, int PlantId = 0, List<int>? AllowedPlantIds = null) : IRequest<List<SalesOrderReadyForPlanningDto>>;

public class GetSalesOrdersReadyForPlanningQueryHandler : IRequestHandler<GetSalesOrdersReadyForPlanningQuery, List<SalesOrderReadyForPlanningDto>>
{
    private readonly IApplicationDbContext _context;

    public GetSalesOrdersReadyForPlanningQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<SalesOrderReadyForPlanningDto>> Handle(GetSalesOrdersReadyForPlanningQuery request, CancellationToken cancellationToken)
    {
        var cancelledStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "CANCELLED" && !s.IsDelete)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var plannedItemIds = await (from poi in _context.ProductionOrderItem.AsNoTracking()
                                    join po in _context.ProductionOrder.AsNoTracking() on poi.ProductionOrderId equals po.Id
                                    where !poi.IsDelete && poi.IsActive && poi.SalesOrderItemId.HasValue
                                          && !po.IsDelete && po.IsActive && !cancelledStatusIds.Contains(po.StatusId)
                                    select poi.SalesOrderItemId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        var passStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => !s.IsDelete && (s.StatusCode == "PASS" || s.StatusCode == "TR_PASS"))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var approvedReviews = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(tr => !tr.IsDelete && tr.IsActive && passStatusIds.Contains(tr.StatusId) && !plannedItemIds.Contains(tr.SalesOrderItemId))
            .ToListAsync(cancellationToken);

        if (!approvedReviews.Any())
            return new List<SalesOrderReadyForPlanningDto>();

        var reviewByOrderItemId = approvedReviews.ToDictionary(r => r.SalesOrderItemId);
        var targetOrderItemIds = reviewByOrderItemId.Keys.ToList();

        var itemEntities = await _context.SalesOrderItem.AsNoTracking()
            .Where(i => !i.IsDelete && i.IsActive && targetOrderItemIds.Contains(i.Id))
            .ToListAsync(cancellationToken);

        var targetOrderIds = itemEntities.Select(i => i.SalesOrderId).Distinct().ToList();

        var orderQuery = _context.SalesOrder.AsNoTracking()
            .Where(o => !o.IsDelete && o.IsActive && targetOrderIds.Contains(o.Id));

        if (request.BranchId > 0)
            orderQuery = orderQuery.Where(x => x.BranchId == request.BranchId);

        if (request.PlantId > 0)
            orderQuery = orderQuery.Where(x => x.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            orderQuery = orderQuery.Where(x => request.AllowedPlantIds.Contains(x.PlantId));

        var orders = await orderQuery.ToDictionaryAsync(o => o.Id, cancellationToken);
        if (!orders.Any())
            return new List<SalesOrderReadyForPlanningDto>();

        var validItems = itemEntities.Where(i => orders.ContainsKey(i.SalesOrderId)).ToList();

        var plantIds = orders.Values.Select(o => o.PlantId).Distinct().ToList();
        var plants = await _context.Plant.AsNoTracking()
            .Where(p => plantIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var customerIds = orders.Values.Select(o => o.CustomerId).Distinct().ToList();
        var customers = await _context.Customer.AsNoTracking()
            .Where(c => customerIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var productItemIds = validItems.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => productItemIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var profileIds = validItems.Where(i => i.ProfileId.HasValue).Select(i => i.ProfileId!.Value).Distinct().ToList();
        var profiles = await _context.ProfileMaster.AsNoTracking()
            .Where(pr => profileIds.Contains(pr.Id))
            .ToDictionaryAsync(pr => pr.Id, cancellationToken);

        var alloyIds = validItems.Where(i => i.AlloyId.HasValue).Select(i => i.AlloyId!.Value).Distinct().ToList();
        var alloys = await _context.Alloy.AsNoTracking()
            .Where(a => alloyIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var temperIds = validItems.Where(i => i.TemperId.HasValue).Select(i => i.TemperId!.Value).Distinct().ToList();
        var tempers = await _context.Temper.AsNoTracking()
            .Where(t => temperIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

        var uomIds = validItems.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var dieIds = approvedReviews.Where(r => r.RequiredDieId.HasValue).Select(r => r.RequiredDieId!.Value).Distinct().ToList();
        var dies = await _context.DieMaster.AsNoTracking()
            .Where(d => dieIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        var bomIds = approvedReviews.Where(r => r.RequiredBOMId.HasValue).Select(r => r.RequiredBOMId!.Value).Distinct().ToList();
        var boms = await _context.BillOfMaterial.AsNoTracking()
            .Where(b => bomIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, cancellationToken);

        var routeIds = approvedReviews.Where(r => r.RequiredProcessRouteId.HasValue).Select(r => r.RequiredProcessRouteId!.Value).Distinct().ToList();
        var routes = await _context.ProcessRouteMaster.AsNoTracking()
            .Where(r => routeIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, cancellationToken);

        var statuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => passStatusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        return validItems.Select(i =>
        {
            orders.TryGetValue(i.SalesOrderId, out var o);
            reviewByOrderItemId.TryGetValue(i.Id, out var tr);
            plants.TryGetValue(o?.PlantId ?? 0, out var pl);
            customers.TryGetValue(o?.CustomerId ?? 0, out var c);
            itemMasters.TryGetValue(i.ItemId, out var it);
            profiles.TryGetValue(i.ProfileId ?? 0, out var pr);
            alloys.TryGetValue(i.AlloyId ?? 0, out var al);
            tempers.TryGetValue(i.TemperId ?? 0, out var tm);
            uoms.TryGetValue(i.UomId, out var u);
            dies.TryGetValue(tr?.RequiredDieId ?? 0, out var die);
            boms.TryGetValue(tr?.RequiredBOMId ?? 0, out var bom);
            routes.TryGetValue(tr?.RequiredProcessRouteId ?? 0, out var rt);
            statuses.TryGetValue(tr?.StatusId ?? 0, out var trSt);

            return new SalesOrderReadyForPlanningDto
            {
                SalesOrderId = o?.Id ?? 0,
                OrderNo = o?.OrderNo ?? string.Empty,
                BranchId = o?.BranchId ?? 0,
                PlantId = o?.PlantId ?? 0,
                PlantName = pl?.PlantName ?? string.Empty,
                CustomerId = o?.CustomerId ?? 0,
                CustomerCode = c?.CustomerCode ?? string.Empty,
                CustomerName = c?.BusinessName ?? string.Empty,
                CustomerPONo = o?.CustomerPONo,
                OrderDate = o?.OrderDate ?? System.DateTime.MinValue,
                RequiredDeliveryDate = o?.RequiredDeliveryDate,
                SalesOrderItemId = i.Id,
                LineNo = i.LineNo,
                ItemId = i.ItemId,
                ItemCode = it?.ItemCode ?? string.Empty,
                ItemName = it?.ItemName ?? string.Empty,
                ProfileId = i.ProfileId,
                ProfileCode = pr?.ProfileCode,
                ProfileName = pr?.ProfileName,
                AlloyId = i.AlloyId,
                AlloyCode = al?.AlloyCode,
                TemperId = i.TemperId,
                TemperCode = tm?.TemperCode,
                RequiredLengthMm = i.RequiredLengthMm,
                OrderQuantity = i.OrderQuantity,
                UomId = i.UomId,
                UomCode = u?.UomCode ?? string.Empty,
                TechnicalReviewId = tr?.Id ?? 0,
                ReviewNo = tr?.ReviewNo ?? string.Empty,
                TechnicalReviewStatusCode = trSt?.StatusCode ?? "PASS",
                TechnicalReviewDate = tr?.ReviewDate ?? System.DateTime.MinValue,
                RequiredDieId = tr?.RequiredDieId,
                RequiredDieCode = die?.DieCode,
                RequiredBOMId = tr?.RequiredBOMId,
                RequiredBOMCode = bom?.BOMCode,
                RequiredProcessRouteId = tr?.RequiredProcessRouteId,
                RequiredProcessRouteCode = rt?.RouteCode
            };
        })
        .OrderBy(x => x.RequiredDeliveryDate.HasValue ? 0 : 1)
        .ThenBy(x => x.RequiredDeliveryDate)
        .ThenBy(x => x.OrderNo)
        .ThenBy(x => x.LineNo)
        .ToList();
    }
}
