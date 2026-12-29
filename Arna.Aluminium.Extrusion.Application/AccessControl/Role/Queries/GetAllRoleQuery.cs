using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Queries;

public record GetAllRoleQuery(int RoleId = 0, int BranchId = 0) : IRequest<List<RoleDto>>;

public class GetAllRoleQueryHandler : IRequestHandler<GetAllRoleQuery, List<RoleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRoleQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<RoleDto>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
    {
        // Only return non-deleted, active roles
        var query = _context.Role.AsNoTracking().Where(r => !r.IsDelete && r.IsActive).AsQueryable();

        // If branch is specified, only return that branch's roles (do NOT leak global role SuperAdmin)
        if (request.BranchId > 0)
        {
            query = query.Where(r => r.BranchId == request.BranchId);
        }

        if (request.RoleId > 1)
        {
            var userRole = await _context.Role.AsNoTracking().FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);
            if (userRole != null)
            {
                query = query.Where(r => r.RoleLevel >= userRole.RoleLevel);
            }
        }

        var roles = await query
            .OrderBy(r => r.RoleLevel)
            .ThenBy(r => r.RoleName)
            .ToListAsync(cancellationToken);

        var branchIds = roles.Where(r => r.BranchId.HasValue && r.BranchId.Value > 0).Select(r => r.BranchId!.Value).Distinct().ToList();
        var branches = await _context.Branch.AsNoTracking()
            .Where(c => branchIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        return roles.Select(r => new RoleDto
        {
            Id = r.Id,
            BranchId = r.BranchId,
            BranchName = (r.BranchId.HasValue && branches.TryGetValue(r.BranchId.Value, out var cName)) ? cName : "Global",
            RoleName = r.RoleName,
            RoleLevel = r.RoleLevel,
            IsActive = r.IsActive
        }).ToList();
    }
}
