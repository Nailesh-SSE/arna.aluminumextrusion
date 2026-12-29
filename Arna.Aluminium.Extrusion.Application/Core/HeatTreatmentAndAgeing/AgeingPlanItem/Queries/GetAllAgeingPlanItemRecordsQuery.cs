using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Queries;

public record GetAllAgeingPlanItemRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<AgeingPlanItemRecordDto>>;

public sealed class GetAllAgeingPlanItemRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllAgeingPlanItemRecordsQuery, List<AgeingPlanItemRecordDto>>
{
    public async Task<List<AgeingPlanItemRecordDto>> Handle(GetAllAgeingPlanItemRecordsQuery request, CancellationToken ct)
    {
        var query = context.AgeingPlanItem.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}