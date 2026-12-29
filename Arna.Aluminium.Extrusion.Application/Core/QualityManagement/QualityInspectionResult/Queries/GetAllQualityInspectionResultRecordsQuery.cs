using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Queries;

public record GetAllQualityInspectionResultRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityInspectionResultRecordDto>>;

public sealed class GetAllQualityInspectionResultRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityInspectionResultRecordsQuery, List<QualityInspectionResultRecordDto>>
{
    public async Task<List<QualityInspectionResultRecordDto>> Handle(GetAllQualityInspectionResultRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityInspectionResult.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}