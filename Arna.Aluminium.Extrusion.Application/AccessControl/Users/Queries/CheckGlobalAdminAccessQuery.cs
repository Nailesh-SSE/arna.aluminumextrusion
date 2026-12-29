using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;

public record CheckGlobalAdminAccessQuery(int UserId) : IRequest<bool>;

public class CheckGlobalAdminAccessQueryHandler : IRequestHandler<CheckGlobalAdminAccessQuery, bool>
{
    private readonly IApplicationDbContext _context;

    public CheckGlobalAdminAccessQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CheckGlobalAdminAccessQuery request, CancellationToken cancellationToken)
    {
        if (request.UserId <= 0)
        {
            return false;
        }

        var user = await _context.Users.AsNoTracking()
            .Where(u => u.Id == request.UserId && !u.IsDelete && u.IsActive)
            .Select(u => new { u.IsGlobal, u.UserName })
            .FirstOrDefaultAsync(cancellationToken);

        if (user != null && (user.IsGlobal || string.Equals(user.UserName, "admin", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        var userRole = await (from ur in _context.UsersInRole.AsNoTracking()
                              join r in _context.Role.AsNoTracking() on ur.RoleId equals r.Id
                              where ur.UserId == request.UserId && ur.IsActive && !ur.IsDelete && r.IsActive && !r.IsDelete
                              select new { r.Id, r.RoleName, r.RoleLevel })
            .FirstOrDefaultAsync(cancellationToken);

        return userRole != null &&
               (userRole.Id == 1 ||
                string.Equals(userRole.RoleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
                userRole.RoleLevel == 2 ||
                string.Equals(userRole.RoleName, "Branch SuperAdmin", StringComparison.OrdinalIgnoreCase));
    }
}
