using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Queries;

public record GetGroupedRolePermissionsQuery(int RoleId) : IRequest<Dictionary<string, List<string>>>;

public class GetGroupedRolePermissionsQueryHandler : IRequestHandler<GetGroupedRolePermissionsQuery, Dictionary<string, List<string>>>
{
    private readonly IApplicationDbContext _context;

    public GetGroupedRolePermissionsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<Dictionary<string, List<string>>> Handle(GetGroupedRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        var result = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        // SuperAdmin (RoleId == 1) always has unrestricted permissions across all forms
        if (request.RoleId == 1)
        {
            var allForms = await _context.Forms.AsNoTracking().Where(f => f.IsActive && !f.IsDelete).ToListAsync(cancellationToken);
            var allRules = await _context.FormBusinessRules.AsNoTracking().Where(r => r.IsActive && !r.IsDelete).ToListAsync(cancellationToken);

            foreach (var form in allForms)
            {
                var ruleCodes = allRules.Where(r => r.FormId == form.Id).Select(r => r.RulesCode).Distinct().ToList();
                if (!ruleCodes.Any())
                {
                    ruleCodes = new List<string> { "VIEW", "ADD", "EDIT", "DELETE", "SHOWINMENU" };
                }

                result[form.FormName] = ruleCodes;
                if (!string.IsNullOrWhiteSpace(form.FormCode))
                    result[form.FormCode] = ruleCodes;
                if (!string.IsNullOrWhiteSpace(form.FormUrl))
                    result[form.FormUrl] = ruleCodes;
            }
            return result;
        }

        var permissions = await (from p in _context.FormRulesPermission.AsNoTracking()
                                 join f in _context.Forms.AsNoTracking() on p.FormId equals f.Id
                                 join r in _context.FormBusinessRules.AsNoTracking() on p.FormRulesId equals r.Id
                                 where p.RoleId == request.RoleId && p.IsAllowRules && p.IsActive && !p.IsDelete && f.IsActive && !f.IsDelete && r.IsActive && !r.IsDelete
                                 select new
                                 {
                                     f.Id,
                                     f.FormName,
                                     f.FormCode,
                                     f.FormUrl,
                                     r.RulesCode
                                 }).ToListAsync(cancellationToken);

        foreach (var group in permissions.GroupBy(p => p.Id))
        {
            var codes = group.Select(g => g.RulesCode).Distinct().ToList();
            var form = group.First();

            if (!string.IsNullOrWhiteSpace(form.FormName))
                result[form.FormName] = codes;
            if (!string.IsNullOrWhiteSpace(form.FormCode))
                result[form.FormCode] = codes;
            if (!string.IsNullOrWhiteSpace(form.FormUrl))
                result[form.FormUrl] = codes;
        }

        return result;
    }
}
