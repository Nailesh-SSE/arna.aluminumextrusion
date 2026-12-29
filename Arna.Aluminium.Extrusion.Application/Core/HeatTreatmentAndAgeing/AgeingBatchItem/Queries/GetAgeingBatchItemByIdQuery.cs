using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Queries;

public record GetAgeingBatchItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<AgeingBatchItemRecordDto>>;

public sealed class GetAgeingBatchItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAgeingBatchItemByIdQuery, Result<AgeingBatchItemRecordDto>>
{
    public async Task<Result<AgeingBatchItemRecordDto>> Handle(GetAgeingBatchItemByIdQuery request, CancellationToken ct)
    {
        var query = context.AgeingBatchItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<AgeingBatchItemRecordDto>.Success(dto)
            : Result<AgeingBatchItemRecordDto>.Failure("AgeingBatchItem record not found.");
    }
}