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
        if (r.BranchId.HasValue && r.BranchId.Value > 0)
        {
            var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == r.BranchId.Value && !c.IsDelete && c.IsActive, cancellationToken);
            compName = comp?.Name;
        }

        return new RoleDto
        {
            Id = r.Id,
            BranchId = r.BranchId,
            BranchName = compName ?? "Global",
            RoleName = r.RoleName,
            RoleLevel = r.RoleLevel,
            IsActive = r.IsActive
        };
    }
}
