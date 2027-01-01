using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Queries;

public record GetAllUsersInRoleQuery(int BranchId = 0) : IRequest<List<UsersInRoleDto>>;

public class GetAllUsersInRoleQueryHandler : IRequestHandler<GetAllUsersInRoleQuery, List<UsersInRoleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsersInRoleQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<UsersInRoleDto>> Handle(GetAllUsersInRoleQuery request, CancellationToken cancellationToken)
    {
        // 1. Fetch only non-deleted, active UsersInRole records directly (NO JOINs that can drop data)
        var query = _context.UsersInRole
            .AsNoTracking()
            .Where(ur => !ur.IsDelete && ur.IsActive);

        if (request.BranchId > 0)
        {
            query = query.Where(ur => ur.BranchId == request.BranchId || ur.BranchId == null);
        }

        var list = await query.ToListAsync(cancellationToken);

        // 2. Fetch lookup dictionaries for display names
        var usersLookup = await _context.Users
            .AsNoTracking()
            .Where(u => !u.IsDelete && u.IsActive)
            .ToDictionaryAsync(u => u.Id, u => $"{u.FirstName} {u.LastName} ({u.UserName})", cancellationToken);

        var rolesLookup = await _context.Role
            .AsNoTracking()
            .Where(r => !r.IsDelete && r.IsActive)
            .ToDictionaryAsync(r => r.Id, r => r.RoleName, cancellationToken);

        var companiesLookup = await _context.Company
            .AsNoTracking()
            .Where(h => !h.IsDelete)
            .ToDictionaryAsync(h => h.Id, h => h.CompanyName, cancellationToken);

        var branchesLookup = await _context.Branch
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive)
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        var plantsLookup = await _context.Plant
            .AsNoTracking()
            .Where(p => !p.IsDelete && p.IsActive)
            .ToDictionaryAsync(p => p.Id, p => $"{p.PlantName} ({p.PlantCode})", cancellationToken);

        return list.Select(ur =>
        {
            var selectedIds = new List<int>();
            var assignedNames = new List<string>();

            if (ur.AccessScope == Domain.Enums.AccessScope.Plant)
            {
                if (!string.IsNullOrWhiteSpace(ur.PlantIds))
                {
                    try
                    {
                        var parsed = JsonSerializer.Deserialize<List<int>>(ur.PlantIds);
                        if (parsed != null) selectedIds = parsed;
                    }
                    catch
                    {
                        // Ignore JSON error
                    }
                }

                foreach (var pId in selectedIds)
                {
                    if (plantsLookup.TryGetValue(pId, out var pName))
                    {
                        assignedNames.Add(pName);
                    }
                }
            }

            var plantDisplay = ur.AccessScope == Domain.Enums.AccessScope.Company
                ? "Company Wide"
                : (ur.AccessScope == Domain.Enums.AccessScope.Branch)
                    ? "Branch Wide (All Plants)"
                    : (assignedNames.Any() ? string.Join(", ", assignedNames) : "None Assigned");

            var userName = usersLookup.TryGetValue(ur.UserId, out var uName) ? uName : $"User #{ur.UserId}";
            var roleName = rolesLookup.TryGetValue(ur.RoleId, out var rName) ? rName : "User";
            var branchName = ur.BranchId.HasValue && branchesLookup.TryGetValue(ur.BranchId.Value, out var cName) ? cName : "All Branches (Global)";

            return new UsersInRoleDto
            {
                Id = ur.Id,
                UserId = ur.UserId,
                UserName = userName,
                RoleId = ur.RoleId,
                RoleName = roleName,
                CompanyId = ur.CompanyId,
                CompanyName = ur.CompanyId.HasValue && companiesLookup.TryGetValue(ur.CompanyId.Value, out var hoName) ? hoName : string.Empty,
                BranchId = ur.BranchId ?? 0,
                BranchName = branchName,
                AccessScope = (Share.Enums.AccessScope)ur.AccessScope,
                PlantIds = ur.PlantIds,
                SelectedPlantIds = selectedIds,
                AssignedPlantNames = assignedNames,
                PlantNamesDisplay = plantDisplay,
                IsActive = ur.IsActive,
                CreatedBy = ur.CreatedBy,
                CreatedOn = ur.CreatedOn,
                UpdatedBy = ur.UpdatedBy,
                UpdatedOn = ur.UpdatedOn
            };
        }).OrderBy(x => x.BranchName).ThenBy(x => x.UserName).ToList();
    }
}
