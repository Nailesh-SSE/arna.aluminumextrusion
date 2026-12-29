using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Queries;

public record GetAllProductionQualityChecksQuery(
    int BranchId = 0,
    int PlantId = 0,
    int CompanyId = 0,
    string? SubjectType = null) : IRequest<List<ProductionQualityCheckDto>>;

public sealed class GetAllProductionQualityChecksQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllProductionQualityChecksQuery, List<ProductionQualityCheckDto>>
{
    public async Task<List<ProductionQualityCheckDto>> Handle(GetAllProductionQualityChecksQuery request, CancellationToken ct)
    {
        var query = context.ProductionQualityCheck.AsNoTracking().Where(q => !q.IsDelete);

        if (request.CompanyId > 0) query = query.Where(q => q.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(q => q.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(q => q.PlantId == request.PlantId);
        if (!string.IsNullOrWhiteSpace(request.SubjectType))
        {
            var subj = request.SubjectType.Trim().ToUpperInvariant();
            query = query.Where(q => q.SubjectType == subj);
        }

        return await (from q in query
                      join st in context.StatusMaster.AsNoTracking() on q.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby q.Id descending
                      select new ProductionQualityCheckDto
                      {
                          Id = q.Id,
                          CompanyId = q.CompanyId,
                          BranchId = q.BranchId,
                          PlantId = q.PlantId,
                          CheckNo = q.CheckNo,
                          CheckType = "PRODUCTION_QA",
                          SubjectType = q.SubjectType,
                          QualityPlanCheckpointId = q.QualityPlanCheckpointId,
                          ProductionBatchId = q.ProductionBatchId,
                          ProductionOperationId = q.ProductionOperationId,
                          WIPBatchId = q.WIPBatchId,
                          AgeingBatchItemId = q.AgeingBatchItemId,
                          SurfaceTreatmentOrderId = q.SurfaceTreatmentOrderId,
                          SurfaceTreatmentItemId = q.SurfaceTreatmentItemId,
                          ReworkResultId = q.ReworkResultId,
                          DieTrialId = q.DieTrialId,
                          InspectedQuantity = q.InspectedQuantity,
                          InspectedWeight = q.InspectedWeight,
                          UomId = q.UomId,
                          InspectorUserId = q.InspectorUserId,
                          CheckDate = q.CheckDate,
                          InspectedDate = q.InspectedDate,
                          OverallResult = q.OverallResult,
                          StatusId = q.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          Remarks = q.Remarks,
                          RequestKey = q.RequestKey
                      }).Take(500).ToListAsync(ct);
    }
}
