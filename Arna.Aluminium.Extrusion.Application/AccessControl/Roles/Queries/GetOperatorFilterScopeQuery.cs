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
        if (request.UserId <= 0 || request.RoleId == 1)
        {
            return null;
        }

        string? roleName = request.RoleId > 0
            ? await _context.Role.AsNoTracking()
                .Where(r => r.Id == request.RoleId && !r.IsDelete)
                .Select(r => r.RoleName)
                .FirstOrDefaultAsync(cancellationToken)
            : await _context.UsersInRole.AsNoTracking()
                .Where(ur => ur.UserId == request.UserId && !ur.IsDelete)
                .Join(
                    _context.Role.AsNoTracking().Where(r => !r.IsDelete),
                    ur => ur.RoleId,
                    r => r.Id,
                    (ur, r) => new { r.RoleLevel, r.RoleName })
                .OrderBy(x => x.RoleLevel)
                .Select(x => x.RoleName)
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
