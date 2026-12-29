using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Queries;

public record GetAllHomogenizationBatchRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<HomogenizationBatchRecordDto>>;

public sealed class GetAllHomogenizationBatchRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllHomogenizationBatchRecordsQuery, List<HomogenizationBatchRecordDto>>
{
    public async Task<List<HomogenizationBatchRecordDto>> Handle(GetAllHomogenizationBatchRecordsQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationBatch.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new HomogenizationBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BatchNo = e.BatchNo,
                FurnaceMachineProcessId = e.FurnaceMachineProcessId,
                TargetTemperature = e.TargetTemperature,
                TargetSoakTimeMinutes = e.TargetSoakTimeMinutes,
                ActualPeakTemperature = e.ActualPeakTemperature,
                ActualSoakTimeMinutes = e.ActualSoakTimeMinutes,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                OperatorUserId = e.OperatorUserId,
                StatusId = e.StatusId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}