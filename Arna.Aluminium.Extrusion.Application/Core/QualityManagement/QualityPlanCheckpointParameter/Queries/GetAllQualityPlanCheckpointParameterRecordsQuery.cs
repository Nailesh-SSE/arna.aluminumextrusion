using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Queries;

public record GetAllQualityPlanCheckpointParameterRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityPlanCheckpointParameterRecordDto>>;

public sealed class GetAllQualityPlanCheckpointParameterRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityPlanCheckpointParameterRecordsQuery, List<QualityPlanCheckpointParameterRecordDto>>
{
    public async Task<List<QualityPlanCheckpointParameterRecordDto>> Handle(GetAllQualityPlanCheckpointParameterRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityPlanCheckpointParameter.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}