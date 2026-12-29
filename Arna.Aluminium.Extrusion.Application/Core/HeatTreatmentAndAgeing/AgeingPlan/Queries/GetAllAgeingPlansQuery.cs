using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Queries;

public record GetAllAgeingPlansQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0) : IRequest<List<AgeingPlanDto>>;

public sealed class GetAllAgeingPlansQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllAgeingPlansQuery, List<AgeingPlanDto>>
{
    public async Task<List<AgeingPlanDto>> Handle(GetAllAgeingPlansQuery request, CancellationToken ct)
    {
        var query = context.AgeingPlan.AsNoTracking().Where(p => !p.IsDelete);
        if (request.CompanyId > 0) query = query.Where(p => p.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(p => p.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(p => p.PlantId == request.PlantId);

        return await (from p in query
                      join st in context.StatusMaster.AsNoTracking() on p.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby p.Id descending
                      select new AgeingPlanDto
                      {
                          Id = p.Id,
                          PlanNo = p.PlanNo,
                          AgeingType = p.AgeingType,
                          ProfileId = p.ProfileId,
                          TemperId = p.TemperId,
                          MachineProcessMappingId = p.MachineProcessMappingId,
                          TargetTemperature = p.TargetTemperature,
                          SoakTimeMinutes = p.SoakTimeMinutes,
                          PlanDate = p.PlanDate,
                          StatusId = p.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          ItemCount = context.AgeingPlanItem.Count(i => i.AgeingPlanId == p.Id && !i.IsDelete)
                      }).Take(200).ToListAsync(ct);
    }
}
