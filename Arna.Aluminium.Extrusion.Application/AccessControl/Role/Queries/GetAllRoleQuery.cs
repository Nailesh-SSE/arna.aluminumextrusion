using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Queries;

public record GetAllRoleQuery(int RoleId = 0, int BranchId = 0) : IRequest<List<RoleDto>>;

public class GetAllRoleQueryHandler : IRequestHandler<GetAllRoleQuery, List<RoleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRoleQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<RoleDto>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
    {
        // Only return non-deleted, active roles
        var query = _context.Role.AsNoTracking().Where(r => !r.IsDelete && r.IsActive).AsQueryable();

        // If branch is specified, return roles scoped to that branch OR its parent company (company-level roles)
        if (request.BranchId > 0)
        {
            var branchCompanyId = await _context.Branch.AsNoTracking()
                .Where(b => b.Id == request.BranchId)
                .Select(b => b.CompanyId)
                .FirstOrDefaultAsync(cancellationToken);

            query = query.Where(r =>
                r.BranchId == request.BranchId ||
                (branchCompanyId.HasValue && r.CompanyId == branchCompanyId.Value && r.BranchId == null));
        }

        if (request.RoleId > 1)
        {
            var userRole = await _context.Role.AsNoTracking().FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);
            if (userRole != null)
            {
                query = query.Where(r => r.RoleLevel >= userRole.RoleLevel);
            }
        }

        var roles = await query
            .OrderBy(r => r.RoleLevel)
            .ThenBy(r => r.RoleName)
            .ToListAsync(cancellationToken);

        var companyIds = roles.Where(r => r.CompanyId.HasValue && r.CompanyId.Value > 0).Select(r => r.CompanyId!.Value).Distinct().ToList();
        var branchIds = roles.Where(r => r.BranchId.HasValue && r.BranchId.Value > 0).Select(r => r.BranchId!.Value).Distinct().ToList();
        var plantIds = roles.Where(r => r.PlantId.HasValue && r.PlantId.Value > 0).Select(r => r.PlantId!.Value).Distinct().ToList();

        var companies = companyIds.Any()
            ? await _context.Company.AsNoTracking()
                .Where(c => companyIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.CompanyName, cancellationToken)
            : new Dictionary<int, string>();

        var branches = branchIds.Any()
            ? await _context.Branch.AsNoTracking()
                .Where(c => branchIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken)
            : new Dictionary<int, string>();

        var plants = plantIds.Any()
            ? await _context.Plant.AsNoTracking()
                .Where(p => plantIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.PlantName, cancellationToken)
            : new Dictionary<int, string>();

        return roles.Select(r => new RoleDto
        {
            Id = r.Id,
            CompanyId = r.CompanyId,
            CompanyName = (r.CompanyId.HasValue && companies.TryGetValue(r.CompanyId.Value, out var coName)) ? coName : null,
            BranchId = r.BranchId,
            BranchName = (r.BranchId.HasValue && branches.TryGetValue(r.BranchId.Value, out var bName))
                ? bName
                : (r.CompanyId.HasValue && companies.TryGetValue(r.CompanyId.Value, out var compFallback) ? $"{compFallback} (Company)" : "Global"),
            PlantId = r.PlantId,
            PlantName = (r.PlantId.HasValue && plants.TryGetValue(r.PlantId.Value, out var pName)) ? pName : null,
            RoleName = r.RoleName,
            RoleLevel = r.RoleLevel,
            IsActive = r.IsActive
        }).ToList();
    }
}
