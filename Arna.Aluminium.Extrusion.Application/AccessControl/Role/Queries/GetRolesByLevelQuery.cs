using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Queries;

public record GetRolesByLevelQuery(int SessionRoleId = 1) : IRequest<List<RoleDto>>;

public class GetRolesByLevelQueryHandler : IRequestHandler<GetRolesByLevelQuery, List<RoleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRolesByLevelQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<RoleDto>> Handle(GetRolesByLevelQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Role.AsNoTracking().Where(r => r.IsActive && !r.IsDelete);

        if (request.SessionRoleId > 1)
        {
            var sessionRole = await _context.Role.AsNoTracking().FirstOrDefaultAsync(r => r.Id == request.SessionRoleId, cancellationToken);
            if (sessionRole != null)
            {
                query = query.Where(r => r.RoleLevel >= sessionRole.RoleLevel);
            }
        }

        return await query
            .OrderBy(r => r.RoleLevel)
            .ThenBy(r => r.RoleName)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                CompanyId = r.CompanyId,
                BranchId = r.BranchId,
                PlantId = r.PlantId,
                RoleName = r.RoleName,
                RoleLevel = r.RoleLevel,
                IsActive = r.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
