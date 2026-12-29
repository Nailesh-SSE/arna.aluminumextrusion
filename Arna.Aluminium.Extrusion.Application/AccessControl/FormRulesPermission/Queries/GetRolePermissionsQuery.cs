using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Queries;

public record GetRolePermissionsQuery(int RoleId) : IRequest<List<FormRulesPermissionDto>>;

public class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, List<FormRulesPermissionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRolePermissionsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FormRulesPermissionDto>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        return await _context.FormRulesPermission
            .AsNoTracking()
            .Where(p => p.RoleId == request.RoleId && !p.IsDelete && p.IsActive)
            .Select(p => new FormRulesPermissionDto
            {
                Id = p.Id,
                FormRulesId = p.FormRulesId,
                FormId = p.FormId,
                RoleId = p.RoleId,
                IsAllowRules = p.IsAllowRules,
                IsActive = p.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
