using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Queries;

public record GetHomogenizationTemperatureLogByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<HomogenizationTemperatureLogRecordDto>>;

public sealed class GetHomogenizationTemperatureLogByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetHomogenizationTemperatureLogByIdQuery, Result<HomogenizationTemperatureLogRecordDto>>
{
    public async Task<Result<HomogenizationTemperatureLogRecordDto>> Handle(GetHomogenizationTemperatureLogByIdQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationTemperatureLog.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new HomogenizationTemperatureLogRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                HomogenizationBatchId = e.HomogenizationBatchId,
                RecordedAt = e.RecordedAt,
                ZoneNo = e.ZoneNo,
                Temperature = e.Temperature,
                TargetTemperature = e.TargetTemperature,
                RecordedByUserId = e.RecordedByUserId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<HomogenizationTemperatureLogRecordDto>.Success(dto)
            : Result<HomogenizationTemperatureLogRecordDto>.Failure("HomogenizationTemperatureLog record not found.");
    }
}