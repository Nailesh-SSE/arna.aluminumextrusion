using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Queries;

public record GetTechnicalReviewByIdQuery(int Id) : IRequest<TechnicalFeasibilityReviewDto?>;

public class GetTechnicalReviewByIdQueryHandler : IRequestHandler<GetTechnicalReviewByIdQuery, TechnicalFeasibilityReviewDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetTechnicalReviewByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<TechnicalFeasibilityReviewDto?> Handle(GetTechnicalReviewByIdQuery request, CancellationToken cancellationToken)
    {
        var r = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete, cancellationToken);

        if (r == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == r.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == r.PlantId, cancellationToken);
        var u = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.ReviewedByEmployeeId, cancellationToken);
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(s => s.Id == r.StatusId, cancellationToken);

        var i = await _context.SalesOrderItem.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.SalesOrderItemId, cancellationToken);
        var o = i != null ? await _context.SalesOrder.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.SalesOrderId, cancellationToken) : null;
        var c = o != null ? await _context.Customer.AsNoTracking().FirstOrDefaultAsync(x => x.Id == o.CustomerId, cancellationToken) : null;
        var it = i != null ? await _context.ItemMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.ItemId, cancellationToken) : null;
        var pr = (i != null && i.ProfileId.HasValue) ? await _context.ProfileMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.ProfileId.Value, cancellationToken) : null;

        var al = r.RequiredAlloyId.HasValue ? await _context.Alloy.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.RequiredAlloyId.Value, cancellationToken) : null;
        var tm = r.RequiredTemperId.HasValue ? await _context.Temper.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.RequiredTemperId.Value, cancellationToken) : null;
        var die = r.RequiredDieId.HasValue ? await _context.DieMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.RequiredDieId.Value, cancellationToken) : null;
        var bom = r.RequiredBOMId.HasValue ? await _context.BillOfMaterial.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.RequiredBOMId.Value, cancellationToken) : null;
        var route = r.RequiredProcessRouteId.HasValue ? await _context.ProcessRouteMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.RequiredProcessRouteId.Value, cancellationToken) : null;
        var fn = r.RequiredFinishMasterId.HasValue ? await _context.FinishMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.RequiredFinishMasterId.Value, cancellationToken) : null;

        var ordAl = (i != null && i.AlloyId.HasValue) ? await _context.Alloy.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.AlloyId.Value, cancellationToken) : null;
        var ordTm = (i != null && i.TemperId.HasValue) ? await _context.Temper.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.TemperId.Value, cancellationToken) : null;
        var ordFn = (i != null && i.FinishMasterId.HasValue) ? await _context.FinishMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.FinishMasterId.Value, cancellationToken) : null;
        var ordUom = i != null ? await _context.Uom.AsNoTracking().FirstOrDefaultAsync(x => x.Id == i.UomId, cancellationToken) : null;

        var reviewDto = new TechnicalFeasibilityReviewDto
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
            CustomerSpecification = i != null ? i.CustomerSpecification : null,
            DrawingRevision = i != null ? i.DrawingRevision : null,
            DrawingDocumentPath = i != null ? i.DrawingDocumentPath : null,
            RequiredLengthMm = i != null ? i.RequiredLengthMm : null,
            OrderQuantity = i != null ? i.OrderQuantity : 0,
            UomCode = ordUom != null ? ordUom.UomCode : null,
            OrderedAlloyCode = ordAl != null ? ordAl.AlloyCode : null,
            OrderedTemperCode = ordTm != null ? ordTm.TemperCode : null,
            OrderedFinishCode = ordFn != null ? ordFn.FinishCode : null,
            ReviewNo = r.ReviewNo,
            ReviewedByEmployeeId = r.ReviewedByEmployeeId,
            ReviewedByEmployeeName = u != null ? $"{u.FirstName} {u.LastName}".Trim() : string.Empty,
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

        if (_guardService != null)
        {
            var cap = await _guardService.GetTechnicalReviewCapabilityAsync(reviewDto.Id, cancellationToken);
            reviewDto.CanEdit = cap.CanEdit;
            reviewDto.CanDelete = cap.CanDelete;
            reviewDto.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
            reviewDto.ActionLockReason = cap.ActionLockReason;
        }

        return reviewDto;
    }
}
