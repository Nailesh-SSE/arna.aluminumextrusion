using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Queries;

public record GetAllAgeingPlanRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<AgeingPlanRecordDto>>;

public sealed class GetAllAgeingPlanRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllAgeingPlanRecordsQuery, List<AgeingPlanRecordDto>>
{
    public async Task<List<AgeingPlanRecordDto>> Handle(GetAllAgeingPlanRecordsQuery request, CancellationToken ct)
    {
        var query = context.AgeingPlan.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new AgeingPlanRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PlanNo = e.PlanNo,
                ProfileId = e.ProfileId,
                TemperId = e.TemperId,
                MachineProcessMappingId = e.MachineProcessMappingId,
                TargetTemperature = e.TargetTemperature,
                SoakTimeMinutes = e.SoakTimeMinutes,
                PlanDate = e.PlanDate,
                StatusId = e.StatusId,
                AgeingType = e.AgeingType,
                RampRate = e.RampRate,
                CoolingMethod = e.CoolingMethod,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}