using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;

public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IApplicationDbContext _context;

    public GetUserByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var u = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && x.IsActive, cancellationToken);
        if (u == null) return null;

        var mapping = await _context.UsersInRole
            .AsNoTracking()
            .FirstOrDefaultAsync(ur => ur.UserId == u.Id && !ur.IsDelete && ur.IsActive, cancellationToken);

        var role = mapping != null
            ? await _context.Role.AsNoTracking().FirstOrDefaultAsync(r => r.Id == mapping.RoleId && !r.IsDelete && r.IsActive, cancellationToken)
            : null;

        var branch = u.BranchId.HasValue && u.BranchId.Value > 0
            ? await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == u.BranchId.Value && !c.IsDelete && c.IsActive, cancellationToken)
            : (mapping != null
                ? await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == mapping.BranchId && !c.IsDelete && c.IsActive, cancellationToken)
                : null);

        // Parse PlantIds JSON from UsersInRole mapping into a typed list
        var selectedPlantIds = new List<int>();
        if (!string.IsNullOrWhiteSpace(mapping?.PlantIds))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<int>>(mapping.PlantIds);
                if (parsed != null) selectedPlantIds = parsed.Where(id => id > 0).Distinct().ToList();
            }
            catch { /* ignore malformed JSON */ }
        }

        // If no parsed ids yet, fall back to Users.PlantId
        if (!selectedPlantIds.Any() && u.PlantId.HasValue && u.PlantId.Value > 0)
            selectedPlantIds.Add(u.PlantId.Value);

        // Build PlantNamesDisplay
        string plantNamesDisplay = string.Empty;
        string? companyName = null;
        int? effectiveCompanyId = (u.CompanyId.HasValue && u.CompanyId.Value > 0)
            ? u.CompanyId.Value
            : ((mapping?.CompanyId.HasValue == true && mapping.CompanyId.Value > 0)
                ? mapping.CompanyId.Value
                : branch?.CompanyId);

        if (effectiveCompanyId.HasValue && effectiveCompanyId.Value > 0)
        {
            companyName = await _context.Company.AsNoTracking()
                .Where(h => h.Id == effectiveCompanyId.Value && !h.IsDelete)
                .Select(h => h.CompanyName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (mapping?.AccessScope == Domain.Enums.AccessScope.Company)
        {
            plantNamesDisplay = !string.IsNullOrWhiteSpace(companyName) ? $"Company: {companyName}" : "Company Wide";
        }
        else if (mapping?.AccessScope == Domain.Enums.AccessScope.Branch)
        {
            plantNamesDisplay = "Branch Wide (All Plants)";
        }
        else if (selectedPlantIds.Any())
        {
            var plantNames = await _context.Plant
                .AsNoTracking()
                .Where(p => selectedPlantIds.Contains(p.Id) && !p.IsDelete && p.IsActive)
                .Select(p => p.PlantName)
                .ToListAsync(cancellationToken);
            plantNamesDisplay = string.Join(", ", plantNames);
        }

        int effectiveBranchId = (u.BranchId.HasValue && u.BranchId.Value > 0)
            ? u.BranchId.Value
            : (mapping?.BranchId ?? 1);

        var accessScope = mapping != null
            ? (AccessScope)(int)mapping.AccessScope
            : AccessScope.Branch;

        return new UserDto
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
            CompanyName = companyName,
            PlantId = u.PlantId,
            RoleId = mapping?.RoleId ?? u.UserTypeId,
            RoleName = role?.RoleName ?? "User",
            BranchId = effectiveBranchId,
            BranchName = branch?.Name ?? "Default Branch",
            AccessScope = accessScope,
            PlantIds = mapping?.PlantIds,
            SelectedPlantIds = selectedPlantIds,
            PlantNamesDisplay = plantNamesDisplay,
            IsActive = u.IsActive,
            CreatedBy = u.CreatedBy,
            CreatedOn = u.CreatedOn,
            UpdatedBy = u.UpdatedBy,
            UpdatedOn = u.UpdatedOn
        };
    }
}
