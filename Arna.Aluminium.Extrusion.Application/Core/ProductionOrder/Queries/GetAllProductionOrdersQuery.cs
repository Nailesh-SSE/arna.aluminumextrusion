using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;

public record GetAllProductionOrdersQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<ProductionOrderDto>>;

public class GetAllProductionOrdersQueryHandler : IRequestHandler<GetAllProductionOrdersQuery, List<ProductionOrderDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllProductionOrdersQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<ProductionOrderDto>> Handle(GetAllProductionOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ProductionOrder.AsNoTracking()
            .Where(p => !p.IsDelete);

        if (request.BranchId > 0)
            query = query.Where(p => p.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null)
            query = query.Where(p => request.AllowedBranchIds.Contains(p.BranchId));

        if (request.PlantId > 0)
            query = query.Where(p => p.PlantId == request.PlantId);

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(p => request.AllowedPlantIds.Contains(p.PlantId));

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(p => EF.Functions.Like(p.ProductionOrderNo, $"{term}%") ||
                                     (p.OrderType != null && p.OrderType.Contains(term)));
        }

        var projected = from p in query
                        join st in _context.StatusMaster.AsNoTracking() on p.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                        join so in _context.SalesOrder.AsNoTracking() on p.SalesOrderId equals so.Id into soJ from so in soJ.DefaultIfEmpty()
                        where !((st != null && (st.StatusCode == "PENDING" || st.StatusCode == "DRAFT"))
                                && so != null && (so.IsDelete || !so.IsActive))
                        join c in _context.Branch.AsNoTracking() on p.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on p.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join u in _context.Users.AsNoTracking() on p.ReleasedByUserId equals u.Id into uJ from u in uJ.DefaultIfEmpty()
                        orderby p.Id descending
                        select new ProductionOrderDto
                        {
                            Id = p.Id,
                            BranchId = p.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = p.PlantId,
                            PlantCode = pl != null ? pl.PlantCode : string.Empty,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            ProductionOrderNo = p.ProductionOrderNo,
                            SalesOrderId = p.SalesOrderId,
                            SalesOrderNo = so != null ? so.OrderNo : string.Empty,
                            OrderType = p.OrderType,
                            PlannedStartDateTime = p.PlannedStartDateTime,
                            PlannedFinishDateTime = p.PlannedFinishDateTime,
                            StatusId = p.StatusId,
                            StatusCode = st != null ? st.StatusCode : string.Empty,
                            StatusName = st != null ? st.StatusName : string.Empty,
                            ReleasedByUserId = p.ReleasedByUserId,
                            ReleasedByUserName = u != null ? u.UserName : string.Empty,
                            ReleasedOn = p.ReleasedOn,
                            IsActive = p.IsActive,
                            CreatedOn = p.CreatedOn
                        };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? projected.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : projected.Take(DefaultMaxRows);

        var orders = await paged.ToListAsync(cancellationToken);
        if (orders.Count == 0)
            return orders;

        var orderIds = orders.Select(p => p.Id).ToList();

        var items = await (from i in _context.ProductionOrderItem.AsNoTracking()
                           where !i.IsDelete && orderIds.Contains(i.ProductionOrderId)
                           join itm in _context.ItemMaster.AsNoTracking() on i.ItemId equals itm.Id into itmJ from itm in itmJ.DefaultIfEmpty()
                           join uom in _context.Uom.AsNoTracking() on i.UomId equals uom.Id into uJ from uom in uJ.DefaultIfEmpty()
                           join pr in _context.ProfileMaster.AsNoTracking() on i.ProfileId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                           orderby i.LineNo
                           select new ProductionOrderItemDto
                           {
                               Id = i.Id,
                               ProductionOrderId = i.ProductionOrderId,
                               LineNo = i.LineNo,
                               ItemId = i.ItemId,
                               ItemCode = itm != null ? itm.ItemCode : string.Empty,
                               ItemName = itm != null ? itm.ItemName : string.Empty,
                               ProfileId = i.ProfileId,
                               ProfileCode = pr != null ? pr.ProfileCode : string.Empty,
                               PlannedQuantity = i.PlannedQuantity,
                               UomId = i.UomId,
                               UomCode = uom != null ? uom.UomCode : string.Empty,
                               IsActive = i.IsActive
                           }).ToListAsync(cancellationToken);

        var opTimingByOrder = (await (from op in _context.ProductionOperation.AsNoTracking()
                                      join poi in _context.ProductionOrderItem.AsNoTracking() on op.ProductionOrderItemId equals poi.Id
                                      where orderIds.Contains(poi.ProductionOrderId) && !op.IsDelete && op.IsActive && !poi.IsDelete
                                      select new { poi.ProductionOrderId, op.ActualStart, op.ActualEnd })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.ProductionOrderId);

        var itemsByOrder = items.ToLookup(i => i.ProductionOrderId);
        var caps = _guardService != null
            ? await _guardService.GetProductionOrderCapabilitiesAsync(orderIds, cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        foreach (var dto in orders)
        {
            dto.Items = itemsByOrder[dto.Id].ToList();
            if (caps.TryGetValue(dto.Id, out var cap))
            {
                dto.CanEdit = cap.CanEdit;
                dto.CanDelete = cap.CanDelete;
                dto.CanToggleActive = cap.CanToggleActive;
                dto.ActionLockReason = cap.ActionLockReason;
            }

            var opTimings = opTimingByOrder[dto.Id].ToList();
            DateTime? actStart = opTimings.Any(o => o.ActualStart.HasValue) ? opTimings.Where(o => o.ActualStart.HasValue).Min(o => o.ActualStart!.Value) : null;
            DateTime? actFinish = opTimings.Count > 0 && opTimings.All(o => o.ActualEnd.HasValue) ? opTimings.Max(o => o.ActualEnd!.Value) : null;
            dto.ActualStartDateTime = actStart;
            dto.ActualFinishDateTime = actFinish;
            dto.ScheduleStatus = actFinish.HasValue && dto.PlannedFinishDateTime.HasValue
                ? (actFinish.Value > dto.PlannedFinishDateTime.Value ? "COMPLETED_LATE" : (actFinish.Value < dto.PlannedFinishDateTime.Value ? "COMPLETED_EARLY" : "ON_TIME"))
                : (actStart.HasValue && dto.PlannedStartDateTime.HasValue
                    ? (actStart.Value < dto.PlannedStartDateTime.Value ? "EARLY_START" : (actStart.Value > dto.PlannedStartDateTime.Value ? "LATE_START" : "ON_TIME"))
                    : null);
        }

        return orders;
    }
}
