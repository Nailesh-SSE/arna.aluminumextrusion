using System.Text.Json;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRegisters;

internal sealed class ProductionAccess(IApplicationDbContext context, ICurrentUserService selection)
{
    internal async Task<bool> AllowsAsync(int authenticatedUserId, int module, string permission, CancellationToken cancellationToken)
    {
        if (authenticatedUserId <= 0 || selection.RoleId <= 0 || selection.CompanyId <= 0 ||
            selection.BranchId <= 0 || selection.PlantId <= 0) return false;

        var account = await context.Users.AsNoTracking()
            .Where(user => user.Id == authenticatedUserId && user.IsActive && !user.IsDelete && user.IsLoginAllowed)
            .Select(user => new { user.IsGlobal }).SingleOrDefaultAsync(cancellationToken);
        if (account == null) return false;

        var branchIds = context.Branch.AsNoTracking()
            .Where(branch => branch.Id == selection.BranchId && branch.CompanyId == selection.CompanyId &&
                branch.IsActive && !branch.IsDelete && context.Company.Any(office =>
                    office.Id == branch.CompanyId && office.IsActive && !office.IsDelete))
            .Select(branch => branch.Id);
        if (!await context.Plant.AsNoTracking().AnyAsync(plant => plant.Id == selection.PlantId &&
            branchIds.Contains(plant.BranchId) && plant.IsActive && !plant.IsDelete, cancellationToken)) return false;

        var assignments = await context.UsersInRole.AsNoTracking()
            .Where(mapping => mapping.UserId == authenticatedUserId && mapping.RoleId == selection.RoleId &&
                mapping.IsActive && !mapping.IsDelete && context.Role.Any(role => role.Id == mapping.RoleId &&
                    role.IsActive && !role.IsDelete && (role.BranchId == null || role.BranchId == selection.BranchId)))
            .Select(mapping => new { mapping.AccessScope, mapping.CompanyId, mapping.BranchId, mapping.PlantIds })
            .ToListAsync(cancellationToken);
        var hasScope = assignments.Any(mapping => account.IsGlobal || (mapping.AccessScope switch
        {
            AccessScope.Company => mapping.CompanyId == selection.CompanyId,
            AccessScope.Branch => mapping.BranchId == selection.BranchId,
            AccessScope.Plant => mapping.BranchId == selection.BranchId && IncludesPlant(mapping.PlantIds, selection.PlantId),
            _ => false
        }));
        if (!hasScope) return false;

        var formUrl = $"/production/registers/{module}";
        var forms = context.Forms.AsNoTracking().Where(form => form.FormUrl == formUrl && form.IsActive && !form.IsDelete);
        return await context.FormRulesPermission.AsNoTracking().AnyAsync(grant =>
            grant.RoleId == selection.RoleId && grant.IsAllowRules && grant.IsActive && !grant.IsDelete &&
            forms.Any(form => form.Id == grant.FormId) && context.FormBusinessRules.Any(rule =>
                rule.Id == grant.FormRulesId && rule.FormId == grant.FormId && rule.RulesCode == permission &&
                rule.IsActive && !rule.IsDelete && rule.RulesValue), cancellationToken);
    }

    private static bool IncludesPlant(string? plantIds, int selectedPlant)
    {
        if (string.IsNullOrWhiteSpace(plantIds)) return false;
        try { return JsonSerializer.Deserialize<int[]>(plantIds)?.Contains(selectedPlant) == true; }
        catch (JsonException) { return false; }
    }
}
