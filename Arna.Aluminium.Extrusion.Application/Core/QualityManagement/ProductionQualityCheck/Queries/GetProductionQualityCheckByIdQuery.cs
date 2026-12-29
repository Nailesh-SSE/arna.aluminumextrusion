using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Queries;

public record GetProductionQualityCheckByIdQuery(
    int Id,
    int BranchId = 0,
    int PlantId = 0,
    int CompanyId = 0) : IRequest<Result<ProductionQualityCheckDto>>;

public sealed class GetProductionQualityCheckByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductionQualityCheckByIdQuery, Result<ProductionQualityCheckDto>>
{
    public async Task<Result<ProductionQualityCheckDto>> Handle(GetProductionQualityCheckByIdQuery request, CancellationToken ct)
    {
        var query = context.ProductionQualityCheck.AsNoTracking()
            .Where(q => q.Id == request.Id && !q.IsDelete);

        if (request.CompanyId > 0) query = query.Where(q => q.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(q => q.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(q => q.PlantId == request.PlantId);

        var dto = await (from q in query
                         join st in context.StatusMaster.AsNoTracking() on q.StatusId equals st.Id into stg
                         from st in stg.DefaultIfEmpty()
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
                         }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<ProductionQualityCheckDto>.Success(dto)
            : Result<ProductionQualityCheckDto>.Failure("Production quality check not found.");
    }
}
