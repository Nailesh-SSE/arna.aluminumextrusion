using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Queries;

public record GetQualityMeasurementByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityMeasurementRecordDto>>;

public sealed class GetQualityMeasurementByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityMeasurementByIdQuery, Result<QualityMeasurementRecordDto>>
{
    public async Task<Result<QualityMeasurementRecordDto>> Handle(GetQualityMeasurementByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityMeasurement.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityMeasurementRecordDto>.Success(dto)
            : Result<QualityMeasurementRecordDto>.Failure("QualityMeasurement record not found.");
    }
}