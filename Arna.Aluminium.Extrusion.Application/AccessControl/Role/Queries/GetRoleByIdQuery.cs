using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Queries;

public record GetRoleByIdQuery(int Id) : IRequest<RoleDto?>;

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleDto?>
{
    private readonly IApplicationDbContext _context;

    public GetRoleByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var r = await _context.Role.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && x.IsActive, cancellationToken);
        if (r == null) return null;

        string? compName = null;
        if (r.CompanyId.HasValue && r.CompanyId.Value > 0)
        {
            compName = await _context.Company.AsNoTracking()
                .Where(c => c.Id == r.CompanyId.Value && !c.IsDelete)
                .Select(c => c.CompanyName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        string? branchName = null;
        if (r.BranchId.HasValue && r.BranchId.Value > 0)
        {
            branchName = await _context.Branch.AsNoTracking()
                .Where(c => c.Id == r.BranchId.Value && !c.IsDelete && c.IsActive)
                .Select(c => c.Name)
                .FirstOrDefaultAsync(cancellationToken);
        }

        string? plantName = null;
        if (r.PlantId.HasValue && r.PlantId.Value > 0)
        {
            plantName = await _context.Plant.AsNoTracking()
                .Where(p => p.Id == r.PlantId.Value && !p.IsDelete && p.IsActive)
                .Select(p => p.PlantName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new RoleDto
        {
            Id = r.Id,
            CompanyId = r.CompanyId,
            CompanyName = compName,
            BranchId = r.BranchId,
            BranchName = branchName ?? (compName != null ? $"{compName} (Company)" : "Global"),
            PlantId = r.PlantId,
            PlantName = plantName,
            RoleName = r.RoleName,
            RoleLevel = r.RoleLevel,
            IsActive = r.IsActive
        };
    }
}
