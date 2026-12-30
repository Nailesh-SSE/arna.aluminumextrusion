using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;

public record GetAllUsersQuery(int BranchId = 0, bool IncludeGlobal = true) : IRequest<List<UserDto>>;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .AsNoTracking()
            .Where(u => !u.IsDelete && u.IsActive)
            .ToListAsync(cancellationToken);

        var usersInRole = await _context.UsersInRole
            .AsNoTracking()
            .Where(ur => !ur.IsDelete && ur.IsActive)
            .ToListAsync(cancellationToken);

        var roles = await _context.Role
            .AsNoTracking()
            .Where(r => !r.IsDelete && r.IsActive)
            .ToDictionaryAsync(r => r.Id, r => r.RoleName, cancellationToken);

        var branchMap = await _context.Branch
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive)
            .Select(c => new { c.Id, c.Name, c.CompanyId })
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var companies = await _context.Company
            .AsNoTracking()
            .Where(h => !h.IsDelete)
            .ToDictionaryAsync(h => h.Id, h => h.CompanyName, cancellationToken);

        // Pre-load plant names for scope display (keyed by plant ID)
        var plants = await _context.Plant
            .AsNoTracking()
            .Where(p => !p.IsDelete && p.IsActive)
            .ToDictionaryAsync(p => p.Id, p => p.PlantName, cancellationToken);

        var result = new List<UserDto>();
        foreach (var u in users)
        {
            // Global user accounts are strictly visible only to Global users
            if (!request.IncludeGlobal && u.IsGlobal)
                continue;

            var mapping = usersInRole.FirstOrDefault(ur => ur.UserId == u.Id);
            int roleId = mapping?.RoleId ?? u.UserTypeId;
            int compId = (u.BranchId.HasValue && u.BranchId.Value > 0) ? u.BranchId.Value : (mapping?.BranchId ?? 1);
            branchMap.TryGetValue(compId, out var branchInfo);
            int? effectiveCompanyId = (u.CompanyId.HasValue && u.CompanyId.Value > 0)
                ? u.CompanyId.Value
                : ((mapping?.CompanyId.HasValue == true && mapping.CompanyId.Value > 0)
                    ? mapping.CompanyId.Value
                    : branchInfo?.CompanyId);

            if (request.BranchId > 0 && !u.IsGlobal && compId != request.BranchId)
                continue;

            // Parse PlantIds JSON
            var selectedPlantIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(mapping?.PlantIds))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<List<int>>(mapping.PlantIds);
                    if (parsed != null) selectedPlantIds = parsed.Where(id => id > 0).Distinct().ToList();
                }
                catch { /* ignore */ }
            }
            if (!selectedPlantIds.Any() && u.PlantId.HasValue && u.PlantId.Value > 0)
                selectedPlantIds.Add(u.PlantId.Value);

            var accessScope = mapping != null
                ? (AccessScope)(int)mapping.AccessScope
                : AccessScope.Branch;

            string plantNamesDisplay;
            if (u.IsGlobal)
            {
                plantNamesDisplay = "Global (All Branches)";
            }
            else if (accessScope == AccessScope.Company)
            {
                plantNamesDisplay = effectiveCompanyId.HasValue && companies.TryGetValue(effectiveCompanyId.Value, out var hoDisplay)
                    ? $"Company: {hoDisplay}"
                    : "Company Wide";
            }
            else if (accessScope == AccessScope.Branch)
            {
                plantNamesDisplay = "Branch Wide";
            }
            else
            {
                var names = selectedPlantIds
                    .Where(id => plants.ContainsKey(id))
                    .Select(id => plants[id])
                    .ToList();
                plantNamesDisplay = names.Any() ? string.Join(", ", names) : "None Assigned";
            }

            result.Add(new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                UserName = u.UserName,
                EmailId = u.EmailId,
                ContactNo = u.ContactNo,
                IsLoginAllowed = u.IsLoginAllowed,
                UserTypeId = u.UserTypeId,
                UserType = u.UserType,
                IsGlobal = u.IsGlobal,
                CompanyId = effectiveCompanyId,
                CompanyName = effectiveCompanyId.HasValue && companies.TryGetValue(effectiveCompanyId.Value, out var hoName) ? hoName : null,
                PlantId = u.PlantId,
                RoleId = roleId,
                RoleName = roles.TryGetValue(roleId, out var rName) ? rName : "User",
                BranchId = compId,
                BranchName = branchInfo?.Name ?? "Default Branch",
                AccessScope = accessScope,
                PlantIds = mapping?.PlantIds,
                SelectedPlantIds = selectedPlantIds,
                PlantNamesDisplay = plantNamesDisplay,
                IsActive = u.IsActive,
                CreatedBy = u.CreatedBy,
                CreatedOn = u.CreatedOn,
                UpdatedBy = u.UpdatedBy,
                UpdatedOn = u.UpdatedOn
            });
        }

        return result;
    }
}
