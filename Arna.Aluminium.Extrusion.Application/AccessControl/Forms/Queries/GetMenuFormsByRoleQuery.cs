using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;

public record GetMenuFormsByRoleQuery(int RoleId, int BranchId = 0) : IRequest<List<FormDto>>;

public class GetMenuFormsByRoleQueryHandler : IRequestHandler<GetMenuFormsByRoleQuery, List<FormDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMenuFormsByRoleQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FormDto>> Handle(GetMenuFormsByRoleQuery request, CancellationToken cancellationToken)
    {
        // SuperAdmin (RoleId == 1) always has full access to all active menu forms
        if (request.RoleId == 1)
        {
            return await _context.Forms
                .AsNoTracking()
                .Where(f => f.IsActive && !f.IsDelete && f.ShowInMenu)
                .OrderBy(f => f.DisplayIndex)
                .Select(f => new FormDto
                {
                    Id = f.Id,
                    FormCode = f.FormCode,
                    FormName = f.FormName,
                    ParentId = f.ParentId,
                    FormUrl = f.FormUrl,
                    MenuIconClass = f.MenuIconClass,
                    ShowInMenu = f.ShowInMenu,
                    IsAddEdit = f.IsAddEdit,
                    IsView = f.IsView,
                    DisplayIndex = f.DisplayIndex,
                    IsActive = f.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        // Join FormRulesPermission with FormBusinessRules for SHOWINMENU or VIEW rule
        var permittedFormIds = await (from fp in _context.FormRulesPermission.AsNoTracking()
                                      join fr in _context.FormBusinessRules.AsNoTracking() on fp.FormRulesId equals fr.Id
                                      where fp.RoleId == request.RoleId && fp.IsAllowRules && fp.IsActive && !fp.IsDelete
                                            && (fr.RulesCode == "SHOWINMENU" || fr.RulesCode == "VIEW") && fr.IsActive && !fr.IsDelete
                                      select fp.FormId)
                                      .Distinct()
                                      .ToListAsync(cancellationToken);

        // Also include parent menu containers if any of their child forms are permitted
        var parentIds = await _context.Forms.AsNoTracking()
            .Where(f => permittedFormIds.Contains(f.Id) && f.ParentId.HasValue && f.ParentId.Value > 0)
            .Select(f => f.ParentId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        var allPermittedFormIds = permittedFormIds.Union(parentIds).Distinct().ToList();

        return await _context.Forms
            .AsNoTracking()
            .Where(f => f.IsActive && !f.IsDelete && f.ShowInMenu && allPermittedFormIds.Contains(f.Id))
            .OrderBy(f => f.DisplayIndex)
            .Select(f => new FormDto
            {
                Id = f.Id,
                FormCode = f.FormCode,
                FormName = f.FormName,
                ParentId = f.ParentId,
                FormUrl = f.FormUrl,
                MenuIconClass = f.MenuIconClass,
                ShowInMenu = f.ShowInMenu,
                IsAddEdit = f.IsAddEdit,
                IsView = f.IsView,
                DisplayIndex = f.DisplayIndex,
                IsActive = f.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
