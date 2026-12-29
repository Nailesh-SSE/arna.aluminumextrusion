using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Queries;

public record GetAgeingTemperatureLogByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<AgeingTemperatureLogRecordDto>>;

public sealed class GetAgeingTemperatureLogByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAgeingTemperatureLogByIdQuery, Result<AgeingTemperatureLogRecordDto>>
{
    public async Task<Result<AgeingTemperatureLogRecordDto>> Handle(GetAgeingTemperatureLogByIdQuery request, CancellationToken ct)
    {
        var query = context.AgeingTemperatureLog.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new AgeingTemperatureLogRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                AgeingBatchId = e.AgeingBatchId,
                RecordedAt = e.RecordedAt,
                ZoneNo = e.ZoneNo,
                Temperature = e.Temperature,
                TargetTemperature = e.TargetTemperature,
                RecordedByUserId = e.RecordedByUserId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<AgeingTemperatureLogRecordDto>.Success(dto)
            : Result<AgeingTemperatureLogRecordDto>.Failure("AgeingTemperatureLog record not found.");
    }
}