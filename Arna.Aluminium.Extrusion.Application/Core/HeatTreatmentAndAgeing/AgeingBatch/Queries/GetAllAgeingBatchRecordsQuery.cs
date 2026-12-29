using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Queries;

public record GetAllAgeingBatchRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<AgeingBatchRecordDto>>;

public sealed class GetAllAgeingBatchRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllAgeingBatchRecordsQuery, List<AgeingBatchRecordDto>>
{
    public async Task<List<AgeingBatchRecordDto>> Handle(GetAllAgeingBatchRecordsQuery request, CancellationToken ct)
    {
        var query = context.AgeingBatch.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new AgeingBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                Code = e.Code,
                FurnaceId = e.FurnaceId,
                ChargeDate = e.ChargeDate,
                ChargeShiftId = e.ChargeShiftId,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                StatusId = e.StatusId,
                AgeingPlanId = e.AgeingPlanId,
                TargetTemperature = e.TargetTemperature,
                TargetSoakTimeMinutes = e.TargetSoakTimeMinutes,
                ActualPeakTemperature = e.ActualPeakTemperature,
                ActualSoakTimeMinutes = e.ActualSoakTimeMinutes,
                OperatorUserId = e.OperatorUserId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}