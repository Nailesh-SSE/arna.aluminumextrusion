using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Queries;

public record GetAllAgeingBatchItemRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<AgeingBatchItemRecordDto>>;

public sealed class GetAllAgeingBatchItemRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllAgeingBatchItemRecordsQuery, List<AgeingBatchItemRecordDto>>
{
    public async Task<List<AgeingBatchItemRecordDto>> Handle(GetAllAgeingBatchItemRecordsQuery request, CancellationToken ct)
    {
        var query = context.AgeingBatchItem.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new AgeingBatchItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                AgeingBatchId = e.AgeingBatchId,
                ProductionBatchId = e.ProductionBatchId,
                SourceWIPBatchId = e.SourceWIPBatchId,
                ChargeQuantity = e.ChargeQuantity,
                ChargeWeight = e.ChargeWeight,
                TemperId = e.TemperId,
                AgeingPlanItemId = e.AgeingPlanItemId,
                UomId = e.UomId,
                OutputQuantity = e.OutputQuantity,
                OutputWeight = e.OutputWeight,
                OutputWIPBatchId = e.OutputWIPBatchId,
                ProductionRejectionId = e.ProductionRejectionId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}