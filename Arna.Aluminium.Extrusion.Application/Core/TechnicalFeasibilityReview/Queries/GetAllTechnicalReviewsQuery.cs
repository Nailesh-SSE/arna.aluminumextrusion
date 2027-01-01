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

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Queries;

public record GetAllTechnicalReviewsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<TechnicalFeasibilityReviewDto>>;

public class GetAllTechnicalReviewsQueryHandler : IRequestHandler<GetAllTechnicalReviewsQuery, List<TechnicalFeasibilityReviewDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllTechnicalReviewsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<TechnicalFeasibilityReviewDto>> Handle(GetAllTechnicalReviewsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(r => !r.IsDelete);

        if (request.BranchId > 0)
            query = query.Where(r => r.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null)
            query = query.Where(r => request.AllowedBranchIds.Contains(r.BranchId));

        if (request.PlantId > 0)
            query = query.Where(r => r.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(r => request.AllowedPlantIds.Contains(r.PlantId));

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(r => EF.Functions.Like(r.ReviewNo, $"{term}%"));
        }

        var joined = from r in query
                     join st in _context.StatusMaster.AsNoTracking() on r.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                     join i in _context.SalesOrderItem.AsNoTracking() on r.SalesOrderItemId equals i.Id into iJ from i in iJ.DefaultIfEmpty()
                     join o in _context.SalesOrder.AsNoTracking() on i.SalesOrderId equals o.Id into oJ from o in oJ.DefaultIfEmpty()
                     where !((st != null && (st.StatusCode == "PENDING" || st.StatusCode == "DRAFT" || st.StatusCode == "PENDING_REVIEW"))
                             && (o == null || o.IsDelete || !o.IsActive || i == null || i.IsDelete || !i.IsActive))
                     join c in _context.Customer.AsNoTracking() on o.CustomerId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                     join it in _context.ItemMaster.AsNoTracking() on i.ItemId equals it.Id into itJ from it in itJ.DefaultIfEmpty()
                     join pr in _context.ProfileMaster.AsNoTracking() on i.ProfileId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                     join comp in _context.Branch.AsNoTracking() on r.BranchId equals comp.Id into compJ from comp in compJ.DefaultIfEmpty()
                     join pl in _context.Plant.AsNoTracking() on r.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                     join u in _context.Users.AsNoTracking() on r.ReviewedByEmployeeId equals u.Id into uJ from u in uJ.DefaultIfEmpty()
                     join al in _context.Alloy.AsNoTracking() on r.RequiredAlloyId equals al.Id into alJ from al in alJ.DefaultIfEmpty()
                     join tm in _context.Temper.AsNoTracking() on r.RequiredTemperId equals tm.Id into tmJ from tm in tmJ.DefaultIfEmpty()
                     join die in _context.DieMaster.AsNoTracking() on r.RequiredDieId equals die.Id into dieJ from die in dieJ.DefaultIfEmpty()
                     join bom in _context.BillOfMaterial.AsNoTracking() on r.RequiredBOMId equals bom.Id into bomJ from bom in bomJ.DefaultIfEmpty()
                     join route in _context.ProcessRouteMaster.AsNoTracking() on r.RequiredProcessRouteId equals route.Id into rtJ from route in rtJ.DefaultIfEmpty()
                     join fn in _context.FinishMaster.AsNoTracking() on r.RequiredFinishMasterId equals fn.Id into fnJ from fn in fnJ.DefaultIfEmpty()
                     orderby r.ReviewDate descending, r.Id descending
                     select new TechnicalFeasibilityReviewDto
                     {
                         Id = r.Id,
                         BranchId = r.BranchId,
                         BranchName = comp != null ? comp.Name : string.Empty,
                         PlantId = r.PlantId,
                         PlantName = pl != null ? pl.PlantName : string.Empty,
                         SalesOrderItemId = r.SalesOrderItemId,
                         SalesOrderId = o != null ? o.Id : 0,
                         OrderNo = o != null ? o.OrderNo : string.Empty,
                         OrderLineNo = i != null ? i.LineNo : 0,
                         CustomerName = c != null ? c.BusinessName : string.Empty,
                         OrderedItemCode = it != null ? it.ItemCode : string.Empty,
                         OrderedItemName = it != null ? it.ItemName : string.Empty,
                         ProfileId = i != null ? i.ProfileId : null,
                         ProfileName = pr != null ? pr.ProfileName : null,
                         OrderedProfileCode = pr != null ? pr.ProfileCode : null,
                         ReviewNo = r.ReviewNo,
                         ReviewedByEmployeeId = r.ReviewedByEmployeeId,
                         ReviewedByEmployeeName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                         ReviewDate = r.ReviewDate,
                         StatusId = r.StatusId,
                         StatusCode = st != null ? st.StatusCode : string.Empty,
                         StatusName = st != null ? st.StatusName : string.Empty,
                         TechnicalReport = r.TechnicalReport,
                         RequiredAlloyId = r.RequiredAlloyId,
                         RequiredAlloyCode = al != null ? al.AlloyCode : null,
                         RequiredTemperId = r.RequiredTemperId,
                         RequiredTemperCode = tm != null ? tm.TemperCode : null,
                         RequiredDieId = r.RequiredDieId,
                         RequiredDieCode = die != null ? die.DieCode : null,
                         RequiredBOMId = r.RequiredBOMId,
                         RequiredBOMCode = bom != null ? bom.BOMCode : null,
                         RequiredProcessRouteId = r.RequiredProcessRouteId,
                         RequiredProcessRouteCode = route != null ? route.RouteCode : null,
                         RequiredFinishMasterId = r.RequiredFinishMasterId,
                         RequiredFinishCode = fn != null ? fn.FinishCode : null,
                         NewCustomProfileRequired = r.NewCustomProfileRequired,
                         NewCustomDieRequired = r.NewCustomDieRequired,
                         Remarks = r.Remarks,
                         ReportDocumentPath = r.ReportDocumentPath,
                         IsActive = r.IsActive,
                         CreatedBy = r.CreatedBy,
                         CreatedOn = r.CreatedOn,
                         UpdatedBy = r.UpdatedBy,
                         UpdatedOn = r.UpdatedOn
                     };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? joined.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : joined.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        if (_guardService != null && items.Count > 0)
        {
            var caps = await _guardService.GetTechnicalReviewCapabilitiesAsync(items.Select(x => x.Id).ToList(), cancellationToken);
            foreach (var dto in items)
            {
                if (caps.TryGetValue(dto.Id, out var cap))
                {
                    dto.CanEdit = cap.CanEdit;
                    dto.CanDelete = cap.CanDelete;
                    dto.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
                    dto.ActionLockReason = cap.ActionLockReason;
                }
            }
        }

        return items;
    }
}
