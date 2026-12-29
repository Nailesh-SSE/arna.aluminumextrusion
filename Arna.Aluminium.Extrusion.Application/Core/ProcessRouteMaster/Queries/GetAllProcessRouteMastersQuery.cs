using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;

public record GetAllProcessRouteMastersQuery(int BranchId = 0, int PlantId = 0) : IRequest<List<ProcessRouteMasterDto>>;

public class GetAllProcessRouteMastersQueryHandler : IRequestHandler<GetAllProcessRouteMastersQuery, List<ProcessRouteMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProcessRouteMastersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProcessRouteMasterDto>> Handle(GetAllProcessRouteMastersQuery request, CancellationToken cancellationToken)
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
                    where !r.IsDelete && r.IsActive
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
                        UpdatedOn = r.UpdatedOn,
                        StepCount = _context.ProcessRouteStep.Count(s => s.ProcessRouteMasterId == r.Id && !s.IsDelete && s.IsActive)
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(r => r.BranchId == request.BranchId);
        }

        if (request.PlantId > 0)
        {
            query = query.Where(r => r.PlantId == request.PlantId);
        }

        return await query.OrderBy(r => r.RouteName).ThenByDescending(r => r.VersionNo).ToListAsync(cancellationToken);
    }
}
