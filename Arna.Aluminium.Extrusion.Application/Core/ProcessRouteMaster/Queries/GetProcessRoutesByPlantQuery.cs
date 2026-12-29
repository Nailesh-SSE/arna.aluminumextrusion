using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;

public record GetProcessRoutesByPlantQuery(int PlantId) : IRequest<List<ProcessRouteMasterDto>>;

public class GetProcessRoutesByPlantQueryHandler : IRequestHandler<GetProcessRoutesByPlantQuery, List<ProcessRouteMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProcessRoutesByPlantQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProcessRouteMasterDto>> Handle(GetProcessRoutesByPlantQuery request, CancellationToken cancellationToken)
    {
        var query = from r in _context.ProcessRouteMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on r.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    join s in _context.StatusMaster.AsNoTracking() on r.StatusId equals s.Id into statusGroup
                    from s in statusGroup.DefaultIfEmpty()
                    where r.PlantId == request.PlantId && r.IsActive && !r.IsDelete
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

        return await query.OrderBy(r => r.RouteName).ToListAsync(cancellationToken);
    }
}
