using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Queries;

public record GetUsersInRoleByIdQuery(int Id) : IRequest<UsersInRoleDto?>;

public class GetUsersInRoleByIdQueryHandler : IRequestHandler<GetUsersInRoleByIdQuery, UsersInRoleDto?>
{
    private readonly IApplicationDbContext _context;

    public GetUsersInRoleByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<UsersInRoleDto?> Handle(GetUsersInRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var ur = await _context.UsersInRole
            .AsNoTracking()
            .FirstOrDefaultAsync(map => map.Id == request.Id && !map.IsDelete && map.IsActive, cancellationToken);

        if (ur == null) return null;

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == ur.UserId && !u.IsDelete && u.IsActive, cancellationToken);

        var role = await _context.Role
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == ur.RoleId && !r.IsDelete && r.IsActive, cancellationToken);

        var branch = ur.BranchId.HasValue && ur.BranchId.Value > 0
            ? await _context.Branch
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == ur.BranchId.Value && !c.IsDelete && c.IsActive, cancellationToken)
            : null;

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

            var plantMap = await _context.Plant
                .AsNoTracking()
                .Where(p => selectedIds.Contains(p.Id) && !p.IsDelete && p.IsActive)
                .ToDictionaryAsync(p => p.Id, p => $"{p.PlantName} ({p.PlantCode})", cancellationToken);

            foreach (var pId in selectedIds)
            {
                if (plantMap.TryGetValue(pId, out var pName))
                {
                    assignedNames.Add(pName);
                }
            }
        }

        string companyName = string.Empty;
        if (ur.CompanyId.HasValue && ur.CompanyId.Value > 0)
        {
            companyName = await _context.Company.AsNoTracking()
                .Where(h => h.Id == ur.CompanyId.Value && !h.IsDelete)
                .Select(h => h.CompanyName)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }

        var plantDisplay = ur.AccessScope == Domain.Enums.AccessScope.Company
            ? "Company Wide"
            : (ur.AccessScope == Domain.Enums.AccessScope.Branch)
                ? "Branch Wide (All Plants)"
                : (assignedNames.Any() ? string.Join(", ", assignedNames) : "None Assigned");

        var userName = user != null ? $"{user.FirstName} {user.LastName} ({user.UserName})" : $"User #{ur.UserId}";
        var roleName = role?.RoleName ?? "User";
        var branchName = branch?.Name ?? "All Branches (Global)";

        return new UsersInRoleDto
        {
            Id = ur.Id,
            UserId = ur.UserId,
            UserName = userName,
            RoleId = ur.RoleId,
            RoleName = roleName,
            CompanyId = ur.CompanyId,
            CompanyName = companyName,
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
    }
}
