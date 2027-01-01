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

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;

public record GetAllSalesOrdersQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<SalesOrderDto>>;

public class GetAllSalesOrdersQueryHandler : IRequestHandler<GetAllSalesOrdersQuery, List<SalesOrderDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllSalesOrdersQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<SalesOrderDto>> Handle(GetAllSalesOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.SalesOrder.AsNoTracking()
            .Where(o => !o.IsDelete);

        if (request.BranchId > 0)
            query = query.Where(o => o.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null)
            query = query.Where(o => request.AllowedBranchIds.Contains(o.BranchId));

        if (request.PlantId > 0)
            query = query.Where(o => o.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(o => request.AllowedPlantIds.Contains(o.PlantId));

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(o => EF.Functions.Like(o.OrderNo, $"{term}%") ||
                                     (o.CustomerPONo != null && o.CustomerPONo.Contains(term)));
        }

        var orderedQuery = query
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id);

        var pagedQuery = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? orderedQuery.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : orderedQuery.Take(DefaultMaxRows);

        var orders = await (from o in pagedQuery
                            join comp in _context.Branch.AsNoTracking() on o.BranchId equals comp.Id into compJ from comp in compJ.DefaultIfEmpty()
                            join pl in _context.Plant.AsNoTracking() on o.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                            join c in _context.Customer.AsNoTracking() on o.CustomerId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                            join addr in _context.CustomerDeliveryAddress.AsNoTracking() on o.ShipToAddressId equals addr.Id into aJ from addr in aJ.DefaultIfEmpty()
                            join st in _context.StatusMaster.AsNoTracking() on o.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                            select new SalesOrderDto
                            {
                                Id = o.Id,
                                BranchId = o.BranchId,
                                BranchName = comp != null ? comp.Name : string.Empty,
                                PlantId = o.PlantId,
                                PlantCode = pl != null ? pl.PlantCode : string.Empty,
                                PlantName = pl != null ? pl.PlantName : string.Empty,
                                OrderNo = o.OrderNo,
                                CustomerId = o.CustomerId,
                                CustomerCode = c != null ? c.CustomerCode : string.Empty,
                                CustomerName = c != null ? c.BusinessName : string.Empty,
                                ShipToAddressId = o.ShipToAddressId,
                                ShipToAddress = addr != null ? addr.Address : string.Empty,
                                CustomerPONo = o.CustomerPONo,
                                CustomerPODate = o.CustomerPODate,
                                PaymentTerms = o.PaymentTerms,
                                DeliveryTerms = o.DeliveryTerms,
                                TolerancePercent = o.TolerancePercent,
                                SubTotal = o.SubTotal,
                                TaxAmount = o.TaxAmount,
                                GrandTotal = o.GrandTotal,
                                OrderDate = o.OrderDate,
                                RequiredDeliveryDate = o.RequiredDeliveryDate,
                                StatusId = o.StatusId,
                                StatusCode = st != null ? st.StatusCode : string.Empty,
                                StatusName = st != null ? st.StatusName : string.Empty,
                                Remarks = o.Remarks,
                                IsActive = o.IsActive,
                                CreatedBy = o.CreatedBy,
                                CreatedOn = o.CreatedOn,
                                UpdatedBy = o.UpdatedBy,
                                UpdatedOn = o.UpdatedOn
                            }).ToListAsync(cancellationToken);

        if (orders.Count == 0)
            return orders;

        var orderIds = orders.Select(o => o.Id).ToList();

        var projectedItems = await (from i in _context.SalesOrderItem.AsNoTracking()
                                    where orderIds.Contains(i.SalesOrderId) && !i.IsDelete && i.IsActive
                                    join itm in _context.ItemMaster.AsNoTracking() on i.ItemId equals itm.Id into itmJ from itm in itmJ.DefaultIfEmpty()
                                    join pr in _context.ProfileMaster.AsNoTracking() on i.ProfileId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                                    join al in _context.Alloy.AsNoTracking() on i.AlloyId equals al.Id into alJ from al in alJ.DefaultIfEmpty()
                                    join tm in _context.Temper.AsNoTracking() on i.TemperId equals tm.Id into tmJ from tm in tmJ.DefaultIfEmpty()
                                    join fn in _context.FinishMaster.AsNoTracking() on i.FinishMasterId equals fn.Id into fnJ from fn in fnJ.DefaultIfEmpty()
                                    join u in _context.Uom.AsNoTracking() on i.UomId equals u.Id into uJ from u in uJ.DefaultIfEmpty()
                                    join st in _context.StatusMaster.AsNoTracking() on i.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                                    orderby i.LineNo
                                    select new SalesOrderItemDto
                                    {
                                        Id = i.Id,
                                        SalesOrderId = i.SalesOrderId,
                                        LineNo = i.LineNo,
                                        ItemId = i.ItemId,
                                        ItemCode = itm != null ? itm.ItemCode : string.Empty,
                                        ItemName = itm != null ? itm.ItemName : string.Empty,
                                        ProfileId = i.ProfileId,
                                        ProfileCode = pr != null ? pr.ProfileCode : null,
                                        ProfileDescription = pr != null ? pr.ProfileName : null,
                                        AlloyId = i.AlloyId,
                                        AlloyCode = al != null ? al.AlloyCode : null,
                                        TemperId = i.TemperId,
                                        TemperCode = tm != null ? tm.TemperCode : null,
                                        FinishMasterId = i.FinishMasterId,
                                        FinishCode = fn != null ? fn.FinishCode : null,
                                        RequiredLengthMm = i.RequiredLengthMm,
                                        OrderQuantity = i.OrderQuantity,
                                        UomId = i.UomId,
                                        UomCode = u != null ? u.UomCode : string.Empty,
                                        CustomerSpecification = i.CustomerSpecification,
                                        Remarks = i.Remarks,
                                        StatusId = i.StatusId,
                                        StatusCode = st != null ? st.StatusCode : null,
                                        StatusName = st != null ? st.StatusName : null,
                                        DrawingRevision = i.DrawingRevision,
                                        DrawingDocumentPath = i.DrawingDocumentPath,
                                        IsActive = i.IsActive,
                                        CreatedOn = i.CreatedOn
                                    }).ToListAsync(cancellationToken);

        var itemIds = projectedItems.Select(i => i.Id).ToList();
        if (itemIds.Count > 0)
        {
            var reviewRows = await (from r in _context.TechnicalFeasibilityReview.AsNoTracking()
                                    where itemIds.Contains(r.SalesOrderItemId) && !r.IsDelete && r.IsActive
                                    join st in _context.StatusMaster.AsNoTracking() on r.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                                    orderby r.Id descending
                                    select new { r.SalesOrderItemId, r.Id, r.ReviewNo, StatusCode = st != null ? st.StatusCode : null })
                .ToListAsync(cancellationToken);

            var reviewMap = reviewRows
                .GroupBy(r => r.SalesOrderItemId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var it in projectedItems)
            {
                if (reviewMap.TryGetValue(it.Id, out var tr))
                {
                    it.TechnicalReviewId = tr.Id;
                    it.TechnicalReviewNo = tr.ReviewNo;
                    it.TechnicalReviewStatusCode = tr.StatusCode;
                }
            }
        }

        var itemsByOrder = projectedItems.ToLookup(i => i.SalesOrderId);
        var caps = _guardService != null
            ? await _guardService.GetSalesOrderCapabilitiesAsync(orderIds, cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        foreach (var o in orders)
        {
            o.Items = itemsByOrder[o.Id].ToList();
            if (caps.TryGetValue(o.Id, out var cap))
            {
                o.CanEdit = cap.CanEdit;
                o.CanDelete = cap.CanDelete;
                o.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
                o.ActionLockReason = cap.ActionLockReason;
            }
        }

        return orders;
    }
}
