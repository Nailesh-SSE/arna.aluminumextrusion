using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Roles.Queries;

public record GetOperatorFilterScopeQuery(int UserId, int RoleId) : IRequest<int?>;

public class GetOperatorFilterScopeQueryHandler : IRequestHandler<GetOperatorFilterScopeQuery, int?>
{
    private readonly IApplicationDbContext _context;

    public GetOperatorFilterScopeQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int?> Handle(GetOperatorFilterScopeQuery request, CancellationToken cancellationToken)
    {
        if (request.UserId <= 0)
        {
            return null;
        }

        // Always verify the user's actual active role membership in DB (never trust spoofable X-User-Role-Id)
        var userInfo = await _context.Users.AsNoTracking()
            .Where(u => u.Id == request.UserId && !u.IsDelete && u.IsActive)
            .Select(u => new { u.IsGlobal })
            .FirstOrDefaultAsync(cancellationToken);
        if (userInfo == null)
        {
            return request.UserId;
        }
        if (userInfo.IsGlobal)
        {
            return null;
        }

        var roleName = await _context.UsersInRole.AsNoTracking()
            .Where(ur => ur.UserId == request.UserId && ur.IsActive && !ur.IsDelete)
            .Join(
                _context.Role.AsNoTracking().Where(r => r.IsActive && !r.IsDelete),
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { r.Id, r.RoleLevel, r.RoleName })
            .OrderBy(x => x.RoleLevel)
            .Select(x => x.Id == 1 ? "SuperAdmin" : x.RoleName)
            .FirstOrDefaultAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(roleName) &&
            (roleName.Contains("Admin", StringComparison.OrdinalIgnoreCase) ||
             roleName.Contains("Supervisor", StringComparison.OrdinalIgnoreCase) ||
             roleName.Contains("Manager", StringComparison.OrdinalIgnoreCase) ||
             roleName.Contains("Team Head", StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }

        return request.UserId;
    }
}
