using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Queries;

public record GetAgeingPlanItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<AgeingPlanItemRecordDto>>;

public sealed class GetAgeingPlanItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAgeingPlanItemByIdQuery, Result<AgeingPlanItemRecordDto>>
{
    public async Task<Result<AgeingPlanItemRecordDto>> Handle(GetAgeingPlanItemByIdQuery request, CancellationToken ct)
    {
        var query = context.AgeingPlanItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new AgeingPlanItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                AgeingPlanId = e.AgeingPlanId,
                ProductionBatchId = e.ProductionBatchId,
                TemperId = e.TemperId,
                SourceWIPBatchId = e.SourceWIPBatchId,
                PlannedQuantity = e.PlannedQuantity,
                UomId = e.UomId,
                PlannedWeight = e.PlannedWeight,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<AgeingPlanItemRecordDto>.Success(dto)
            : Result<AgeingPlanItemRecordDto>.Failure("AgeingPlanItem record not found.");
    }
}