using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Queries;

public record GetQualityInspectionResultByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityInspectionResultRecordDto>>;

public sealed class GetQualityInspectionResultByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityInspectionResultByIdQuery, Result<QualityInspectionResultRecordDto>>
{
    public async Task<Result<QualityInspectionResultRecordDto>> Handle(GetQualityInspectionResultByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityInspectionResult.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new QualityInspectionResultRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                QualityCheckId = e.QualityCheckId,
                TestCode = e.TestCode,
                MeasuredValue = e.MeasuredValue,
                TextValue = e.TextValue,
                UomId = e.UomId,
                LowerLimit = e.LowerLimit,
                UpperLimit = e.UpperLimit,
                ResultStatus = e.ResultStatus,
                QualityParameterId = e.QualityParameterId,
                QualityInspectionSampleId = e.QualityInspectionSampleId,
                QualityPlanCheckpointParameterId = e.QualityPlanCheckpointParameterId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityInspectionResultRecordDto>.Success(dto)
            : Result<QualityInspectionResultRecordDto>.Failure("QualityInspectionResult record not found.");
    }
}