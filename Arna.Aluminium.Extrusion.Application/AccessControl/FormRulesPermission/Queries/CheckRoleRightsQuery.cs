using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Queries;

public record CheckRoleRightsQuery(string FormName, int RoleId) : IRequest<RoleRightsResponseDto>;

public class CheckRoleRightsQueryHandler : IRequestHandler<CheckRoleRightsQuery, RoleRightsResponseDto>
{
    private readonly IApplicationDbContext _context;

    public CheckRoleRightsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<RoleRightsResponseDto> Handle(CheckRoleRightsQuery request, CancellationToken cancellationToken)
    {
        var response = new RoleRightsResponseDto();

        var hasConfiguredPermissions = await _context.FormRulesPermission
            .AnyAsync(p => p.RoleId == request.RoleId && !p.IsDelete && p.IsActive, cancellationToken);

        if (request.RoleId == 1 && !hasConfiguredPermissions)
        {
            response.View = true;
            response.Add = true;
            response.Edit = true;
            response.Delete = true;
            return response;
        }

        var rules = await (from p in _context.FormRulesPermission.AsNoTracking()
                           join f in _context.Forms.AsNoTracking() on p.FormId equals f.Id
                           join r in _context.FormBusinessRules.AsNoTracking() on p.FormRulesId equals r.Id
                           where p.RoleId == request.RoleId && p.IsAllowRules && p.IsActive && !p.IsDelete && f.IsActive && !f.IsDelete && r.IsActive && !r.IsDelete
                                 && (f.FormName == request.FormName || f.FormCode == request.FormName || f.FormUrl == request.FormName)
                           select r.RulesCode).ToListAsync(cancellationToken);

        response.View = rules.Any(r => r.Equals("VIEW", StringComparison.OrdinalIgnoreCase) || r.Equals("SHOWINMENU", StringComparison.OrdinalIgnoreCase));
        response.Add = rules.Any(r => r.Equals("ADD", StringComparison.OrdinalIgnoreCase) || r.Equals("CREATE", StringComparison.OrdinalIgnoreCase));
        response.Edit = rules.Any(r => r.Equals("EDIT", StringComparison.OrdinalIgnoreCase) || r.Equals("UPDATE", StringComparison.OrdinalIgnoreCase));
        response.Delete = rules.Any(r => r.Equals("DELETE", StringComparison.OrdinalIgnoreCase));

        return response;
    }
}
