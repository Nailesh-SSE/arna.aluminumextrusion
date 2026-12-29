using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Queries;

public record GetAgeingPlanByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<AgeingPlanRecordDto>>;

public sealed class GetAgeingPlanByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAgeingPlanByIdQuery, Result<AgeingPlanRecordDto>>
{
    public async Task<Result<AgeingPlanRecordDto>> Handle(GetAgeingPlanByIdQuery request, CancellationToken ct)
    {
        var query = context.AgeingPlan.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<AgeingPlanRecordDto>.Success(dto)
            : Result<AgeingPlanRecordDto>.Failure("AgeingPlan record not found.");
    }
}