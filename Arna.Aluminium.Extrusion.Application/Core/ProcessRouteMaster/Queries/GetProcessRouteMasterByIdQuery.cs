using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;

public record GetProcessRouteMasterByIdQuery(int Id) : IRequest<ProcessRouteMasterDto?>;

public class GetProcessRouteMasterByIdQueryHandler : IRequestHandler<GetProcessRouteMasterByIdQuery, ProcessRouteMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetProcessRouteMasterByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ProcessRouteMasterDto?> Handle(GetProcessRouteMasterByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from r in _context.ProcessRouteMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on r.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    join prof in _context.ProfileMaster.AsNoTracking() on r.ProfileId equals prof.Id into profGroup
                    from prof in profGroup.DefaultIfEmpty()
                    join s in _context.StatusMaster.AsNoTracking() on r.StatusId equals s.Id into statusGroup
                    from s in statusGroup.DefaultIfEmpty()
                    where r.Id == request.Id && !r.IsDelete && r.IsActive
                    select new ProcessRouteMasterDto
                    {
                        Id = r.Id,
                        BranchId = r.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = r.PlantId,
                        PlantName = p != null ? p.PlantName : string.Empty,
                        RouteCode = r.RouteCode,
                        RouteName = r.RouteName,
                        ProfileId = r.ProfileId,
                        ProfileCode = prof != null ? prof.ProfileCode : null,
                        ProfileName = prof != null ? prof.ProfileName : null,
                        VersionNo = r.VersionNo,
                        EffectiveFrom = r.EffectiveFrom,
                        EffectiveTo = r.EffectiveTo,
                        StatusId = r.StatusId,
                        StatusCode = s != null ? s.StatusCode : string.Empty,
                        StatusName = s != null ? s.StatusName : string.Empty,
                        IsActive = r.IsActive,
                        CreatedBy = r.CreatedBy,
                        CreatedOn = r.CreatedOn,
                        UpdatedBy = r.UpdatedBy,
                        UpdatedOn = r.UpdatedOn
                    };

        var result = await query.FirstOrDefaultAsync(cancellationToken);
        if (result != null)
        {
            var stepsQuery = from s in _context.ProcessRouteStep.AsNoTracking()
                             join pm in _context.ProcessMaster.AsNoTracking() on s.ProcessId equals pm.Id into pmGroup
                             from pm in pmGroup.DefaultIfEmpty()
                             join mt in _context.MachineType.AsNoTracking() on s.MachineTypeId equals mt.Id into mtGroup
                             from mt in mtGroup.DefaultIfEmpty()
                             join m in _context.Machine.AsNoTracking() on s.MachineId equals m.Id into mGroup
                             from m in mGroup.DefaultIfEmpty()
                             where s.ProcessRouteMasterId == result.Id && !s.IsDelete && s.IsActive
                             orderby s.SequenceNo
                             select new ProcessRouteStepDto
                             {
                                 Id = s.Id,
                                 ProcessRouteMasterId = s.ProcessRouteMasterId,
                                 RouteCode = result.RouteCode,
                                 RouteName = result.RouteName,
                                 SequenceNo = s.SequenceNo,
                                 ProcessId = s.ProcessId,
                                 ProcessCode = pm != null ? pm.ProcessCode : string.Empty,
                                 ProcessName = pm != null ? pm.ProcessName : string.Empty,
                                 MachineTypeId = s.MachineTypeId,
                                 MachineTypeName = mt != null ? mt.MachineTypeName : null,
                                 MachineId = s.MachineId,
                                 MachineCode = m != null ? m.MachineCode : null,
                                 MachineName = m != null ? m.MachineName : null,
                                 IsMandatory = s.IsMandatory,
                                 IsQualityGate = s.IsQualityGate,
                                 QualityPlanCheckpointId = s.QualityPlanCheckpointId,
                                 IsOutsourced = s.IsOutsourced,
                                 IsActive = s.IsActive,
                                 CreatedBy = s.CreatedBy,
                                 CreatedOn = s.CreatedOn,
                                 UpdatedBy = s.UpdatedBy,
                                 UpdatedOn = s.UpdatedOn
                             };

            result.Steps = await stepsQuery.ToListAsync(cancellationToken);
            result.StepCount = result.Steps.Count;
        }

        return result;
    }
}
