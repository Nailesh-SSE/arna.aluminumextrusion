using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Queries;

public record GetAllQualityMeasurementRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityMeasurementRecordDto>>;

public sealed class GetAllQualityMeasurementRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityMeasurementRecordsQuery, List<QualityMeasurementRecordDto>>
{
    public async Task<List<QualityMeasurementRecordDto>> Handle(GetAllQualityMeasurementRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityMeasurement.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new QualityMeasurementRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                QualityInspectionResultId = e.QualityInspectionResultId,
                MeasurementPoint = e.MeasurementPoint,
                ReadingSequence = e.ReadingSequence,
                Value = e.Value,
                MeasuredAt = e.MeasuredAt,
                MeasuredByUserId = e.MeasuredByUserId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}