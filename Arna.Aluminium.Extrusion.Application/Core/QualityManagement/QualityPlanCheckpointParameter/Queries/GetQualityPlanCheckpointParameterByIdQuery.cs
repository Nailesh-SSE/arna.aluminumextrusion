using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Queries;

public record GetQualityPlanCheckpointParameterByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityPlanCheckpointParameterRecordDto>>;

public sealed class GetQualityPlanCheckpointParameterByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityPlanCheckpointParameterByIdQuery, Result<QualityPlanCheckpointParameterRecordDto>>
{
    public async Task<Result<QualityPlanCheckpointParameterRecordDto>> Handle(GetQualityPlanCheckpointParameterByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityPlanCheckpointParameter.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new QualityPlanCheckpointParameterRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                QualityPlanCheckpointId = e.QualityPlanCheckpointId,
                QualityParameterId = e.QualityParameterId,
                SequenceNo = e.SequenceNo,
                LowerLimit = e.LowerLimit,
                UpperLimit = e.UpperLimit,
                TargetValue = e.TargetValue,
                SpecificationText = e.SpecificationText,
                SamplingQuantity = e.SamplingQuantity,
                SamplingUomId = e.SamplingUomId,
                IsMandatory = e.IsMandatory,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityPlanCheckpointParameterRecordDto>.Success(dto)
            : Result<QualityPlanCheckpointParameterRecordDto>.Failure("QualityPlanCheckpointParameter record not found.");
    }
}