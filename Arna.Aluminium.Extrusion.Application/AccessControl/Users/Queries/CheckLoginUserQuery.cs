using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;

public record CheckLoginUserQuery(string UserName, string Password) : IRequest<LoginResponseDto?>;

public class CheckLoginUserQueryHandler : IRequestHandler<CheckLoginUserQuery, LoginResponseDto?>
{
    private readonly IApplicationDbContext _context;

    public CheckLoginUserQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<LoginResponseDto?> Handle(CheckLoginUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u =>
                u.UserName == request.UserName &&
                u.Password == request.Password &&
                !u.IsDelete &&
                u.IsActive, cancellationToken);

        if (user == null || !user.IsLoginAllowed)
            return null;

        var mapping = await _context.UsersInRole
            .AsNoTracking()
            .FirstOrDefaultAsync(ur => ur.UserId == user.Id && !ur.IsDelete && ur.IsActive, cancellationToken);

        int roleId = mapping?.RoleId ?? (user.UserTypeId > 0 ? user.UserTypeId : 0);
        if (roleId <= 0 && !user.IsGlobal)
            return null;

        var rawAccessScope = mapping?.AccessScope ?? Domain.Enums.AccessScope.Branch;
        var role = roleId > 0
            ? await _context.Role.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDelete && r.IsActive, cancellationToken)
            : null;

        if (role == null && !user.IsGlobal)
            return null;

        bool isGlobal = user.IsGlobal || (role != null && (role.Id == 1 || string.Equals(role.RoleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase)));

        int? companyId = user.CompanyId > 0 ? user.CompanyId : null;
        string companyName = string.Empty;
        var allowedBranchIds = new List<int>();
        List<Domain.Entities.AccessControl.Branch> companyBranches = new();

        if (!isGlobal && companyId.HasValue && rawAccessScope == Domain.Enums.AccessScope.Company)
        {
            var ho = await _context.Company.AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == companyId.Value && !h.IsDelete && h.IsActive, cancellationToken);
            companyName = ho?.CompanyName ?? string.Empty;

            companyBranches = await _context.Branch.AsNoTracking()
                .Where(c => c.CompanyId == companyId.Value && !c.IsDelete && c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

            allowedBranchIds = companyBranches.Select(c => c.Id).ToList();
        }

        int branchId = user.BranchId ?? mapping?.BranchId ?? 0;
        if (!isGlobal && branchId <= 0 && !companyBranches.Any())
            return null;
        if (branchId <= 0 && isGlobal)
        {
            branchId = await _context.Branch.AsNoTracking()
                .Where(c => !c.IsDelete && c.IsActive)
                .OrderBy(c => c.Id)
                .Select(c => c.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
        if (companyBranches.Any() && !allowedBranchIds.Contains(branchId))
        {
            branchId = companyBranches.First().Id;
        }

        var branch = companyBranches.FirstOrDefault(c => c.Id == branchId)
            ?? await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == branchId && !c.IsDelete && c.IsActive, cancellationToken);

        if (!companyId.HasValue && branch?.CompanyId > 0)
        {
            companyId = branch.CompanyId;
            companyName = await _context.Company.AsNoTracking()
                .Where(h => h.Id == companyId.Value && !h.IsDelete)
                .Select(h => h.CompanyName)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

            if (!isGlobal && rawAccessScope == Domain.Enums.AccessScope.Company && !companyBranches.Any())
            {
                companyBranches = await _context.Branch.AsNoTracking()
                    .Where(c => c.CompanyId == companyId.Value && !c.IsDelete && c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync(cancellationToken);
                allowedBranchIds = companyBranches.Select(c => c.Id).ToList();
            }
        }

        var accessScope = rawAccessScope;
        if (accessScope != Domain.Enums.AccessScope.Company && user.PlantId.HasValue && user.PlantId.Value > 0)
        {
            accessScope = Domain.Enums.AccessScope.Plant;
        }

        // Fetch active plants for this branch
        var branchPlants = await _context.Plant
            .AsNoTracking()
            .Where(p => p.BranchId == branchId && !p.IsDelete && p.IsActive)
            .OrderBy(p => p.PlantName)
            .ToListAsync(cancellationToken);

        var userPlantDtos = new List<PlantDto>();
        var allowedPlantIds = new List<int>();
        var allowedPlantNames = new List<string>();
        int? primaryPlantId = null;
        string primaryPlantCode = string.Empty;
        string primaryPlantName = string.Empty;
        string plantNamesDisplay;

        if (accessScope == Domain.Enums.AccessScope.Plant)
        {
            var assignedIds = new List<int>();
            if (user.PlantId.HasValue && user.PlantId.Value > 0)
            {
                assignedIds.Add(user.PlantId.Value);
            }

            if (!string.IsNullOrWhiteSpace(mapping?.PlantIds))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<List<int>>(mapping.PlantIds);
                    if (parsed != null)
                    {
                        foreach (var pid in parsed)
                        {
                            if (!assignedIds.Contains(pid)) assignedIds.Add(pid);
                        }
                    }
                }
                catch
                {
                    // Ignore JSON parse errors
                }
            }

            var matchedPlants = branchPlants.Where(p => assignedIds.Contains(p.Id)).ToList();
            if (!matchedPlants.Any() && assignedIds.Any())
            {
                matchedPlants = await _context.Plant
                    .AsNoTracking()
                    .Where(p => assignedIds.Contains(p.Id) && !p.IsDelete && p.IsActive)
                    .OrderBy(p => p.PlantName)
                    .ToListAsync(cancellationToken);
            }

            foreach (var p in matchedPlants)
            {
                allowedPlantIds.Add(p.Id);
                allowedPlantNames.Add(p.PlantName);
                userPlantDtos.Add(new PlantDto
                {
                    Id = p.Id,
                    BranchId = p.BranchId,
                    BranchName = branch?.Name ?? string.Empty,
                    PlantCode = p.PlantCode,
                    PlantName = p.PlantName,
                    Address1 = p.Address1,
                    StateId = p.StateId,
                    City = p.City,
                    IsActive = p.IsActive
                });
            }

            var primary = matchedPlants.FirstOrDefault();
            if (primary != null)
            {
                primaryPlantId = primary.Id;
                primaryPlantCode = primary.PlantCode;
                primaryPlantName = primary.PlantName;
            }

            plantNamesDisplay = allowedPlantNames.Any() ? string.Join(", ", allowedPlantNames) : "None Assigned";
        }
        else
        {
            // Branch Wide access
            foreach (var p in branchPlants)
            {
                allowedPlantIds.Add(p.Id);
                allowedPlantNames.Add(p.PlantName);
                userPlantDtos.Add(new PlantDto
                {
                    Id = p.Id,
                    BranchId = p.BranchId,
                    BranchName = branch?.Name ?? string.Empty,
                    PlantCode = p.PlantCode,
                    PlantName = p.PlantName,
                    Address1 = p.Address1,
                    StateId = p.StateId,
                    City = p.City,
                    IsActive = p.IsActive
                });
            }

            var primary = branchPlants.FirstOrDefault();
            if (primary != null)
            {
                primaryPlantId = primary.Id;
                primaryPlantCode = primary.PlantCode;
                primaryPlantName = primary.PlantName;
            }

            plantNamesDisplay = "Branch Wide (All Plants)";
        }

        var availableBranches = isGlobal
            ? await _context.Branch
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new BranchDto
                {
                    Id = c.Id,
                    BranchName = c.Name,
                    Email = c.Email,
                    PhoneNo = c.PhoneNo,
                    CompanyId = c.CompanyId,
                    IsActive = c.IsActive
                })
                .ToListAsync(cancellationToken)
            : (accessScope == Domain.Enums.AccessScope.Company && companyBranches.Any()
                ? companyBranches.Select(c => new BranchDto
                {
                    Id = c.Id,
                    BranchName = c.Name,
                    Email = c.Email,
                    PhoneNo = c.PhoneNo,
                    CompanyId = c.CompanyId,
                    CompanyName = companyName,
                    IsActive = c.IsActive
                }).ToList()
                : (branch != null ? new List<BranchDto>
                    {
                        new BranchDto
                        {
                            Id = branch.Id,
                            BranchName = branch.Name,
                            Email = branch.Email,
                            PhoneNo = branch.PhoneNo,
                            CompanyId = branch.CompanyId,
                            CompanyName = companyName,
                            IsActive = branch.IsActive
                        }
                    } : new List<BranchDto>()));

        bool isBranchSuperAdmin = !isGlobal && role != null && (
            string.Equals(role.RoleName, "Branch SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
            role.RoleLevel == 2
        );
        bool isAdminRole = role != null && (
            string.Equals(role.RoleName, "Admin", StringComparison.OrdinalIgnoreCase) ||
            role.RoleLevel == 3
        );

        bool canManageMultiplePlants;
        if (isGlobal || isBranchSuperAdmin || accessScope == Domain.Enums.AccessScope.Company)
        {
            canManageMultiplePlants = true;
        }
        else if (isAdminRole)
        {
            if (accessScope == Domain.Enums.AccessScope.Branch)
            {
                canManageMultiplePlants = branchPlants.Count > 1;
            }
            else
            {
                canManageMultiplePlants = allowedPlantIds.Count > 1;
            }
        }
        else
        {
            if (accessScope == Domain.Enums.AccessScope.Branch)
            {
                canManageMultiplePlants = branchPlants.Count > 1;
            }
            else
            {
                canManageMultiplePlants = allowedPlantIds.Count > 1;
            }
        }

        // If the user is assigned only one plant, lock primaryPlantId directly to it
        if (allowedPlantIds.Count == 1 && primaryPlantId == null)
        {
            primaryPlantId = allowedPlantIds[0];
            primaryPlantName = allowedPlantNames.FirstOrDefault() ?? string.Empty;
            primaryPlantCode = userPlantDtos.FirstOrDefault()?.PlantCode ?? string.Empty;
        }

        return new LoginResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            RoleId = roleId,
            RoleName = role?.RoleName ?? (isGlobal ? "SuperAdmin" : "User"),
            BranchId = branchId,
            BranchName = branch?.Name ?? "Arna Aluminium Extrusion Pvt Ltd",
            IsLoginAllowed = user.IsLoginAllowed,
            IsDisplayMachine = false,
            IsGlobal = isGlobal,
            CompanyId = companyId,
            CompanyName = companyName,
            AllowedBranchIds = allowedBranchIds,
            AvailableBranches = availableBranches,
            AccessScope = (Share.Enums.AccessScope)accessScope,
            PlantId = primaryPlantId,
            PlantCode = primaryPlantCode,
            PlantName = primaryPlantName,
            PlantIds = mapping?.PlantIds,
            AllowedPlantIds = allowedPlantIds,
            AllowedPlantNames = allowedPlantNames,
            UserPlants = userPlantDtos,
            PlantNamesDisplay = plantNamesDisplay,
            CanManageMultiplePlants = canManageMultiplePlants
        };
    }
}
