using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Queries;

public record GetAllProcessRouteStepsQuery(int ProcessRouteMasterId = 0) : IRequest<List<ProcessRouteStepDto>>;

public class GetAllProcessRouteStepsQueryHandler : IRequestHandler<GetAllProcessRouteStepsQuery, List<ProcessRouteStepDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProcessRouteStepsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProcessRouteStepDto>> Handle(GetAllProcessRouteStepsQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.ProcessRouteStep.AsNoTracking()
                    join r in _context.ProcessRouteMaster.AsNoTracking() on s.ProcessRouteMasterId equals r.Id into rmGroup
                    from r in rmGroup.DefaultIfEmpty()
                    join p in _context.ProcessMaster.AsNoTracking() on s.ProcessId equals p.Id into pmGroup
                    from p in pmGroup.DefaultIfEmpty()
                    join mt in _context.MachineType.AsNoTracking() on s.MachineTypeId equals mt.Id into mtGroup
                    from mt in mtGroup.DefaultIfEmpty()
                    join m in _context.Machine.AsNoTracking() on s.MachineId equals m.Id into mGroup
                    from m in mGroup.DefaultIfEmpty()
                    where !s.IsDelete && s.IsActive
                    select new ProcessRouteStepDto
                    {
                        Id = s.Id,
                        ProcessRouteMasterId = s.ProcessRouteMasterId,
                        RouteCode = r != null ? r.RouteCode : string.Empty,
                        RouteName = r != null ? r.RouteName : string.Empty,
                        SequenceNo = s.SequenceNo,
                        ProcessId = s.ProcessId,
                        ProcessCode = p != null ? p.ProcessCode : string.Empty,
                        ProcessName = p != null ? p.ProcessName : string.Empty,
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

        if (request.ProcessRouteMasterId > 0)
        {
            query = query.Where(s => s.ProcessRouteMasterId == request.ProcessRouteMasterId);
        }

        return await query.OrderBy(s => s.SequenceNo).ToListAsync(cancellationToken);
    }
}
