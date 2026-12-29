using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Queries;

public record GetAllHomogenizationTemperatureLogRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<HomogenizationTemperatureLogRecordDto>>;

public sealed class GetAllHomogenizationTemperatureLogRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllHomogenizationTemperatureLogRecordsQuery, List<HomogenizationTemperatureLogRecordDto>>
{
    public async Task<List<HomogenizationTemperatureLogRecordDto>> Handle(GetAllHomogenizationTemperatureLogRecordsQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationTemperatureLog.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}