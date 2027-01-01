using AccessControlRole = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Role;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;

public class CreateRoleCommand : IRequest<Result<int>>
{
    public CreateRoleDto Dto { get; set; } = new();

    public CreateRoleCommand() { }
    public CreateRoleCommand(CreateRoleDto dto) => Dto = dto;
}

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateRoleCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        int? companyId = (request.Dto.CompanyId.HasValue && request.Dto.CompanyId.Value > 0) ? request.Dto.CompanyId.Value : null;
        int? branchId = (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value > 0) ? request.Dto.BranchId.Value : null;
        int? plantId = (request.Dto.PlantId.HasValue && request.Dto.PlantId.Value > 0) ? request.Dto.PlantId.Value : null;

        if (plantId.HasValue && !branchId.HasValue)
        {
            var plant = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == plantId.Value && !p.IsDelete, cancellationToken);
            if (plant == null) return Result<int>.Failure("Selected plant was not found.");
            branchId = plant.BranchId;
        }

        if (branchId.HasValue && !companyId.HasValue)
        {
            companyId = await _context.Branch.AsNoTracking()
                .Where(b => b.Id == branchId.Value && !b.IsDelete)
                .Select(b => b.CompanyId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var normalizedName = request.Dto.RoleName.Trim();
        if (string.Equals(normalizedName, "SuperAdmin", StringComparison.OrdinalIgnoreCase) || request.Dto.RoleLevel <= 1)
            return Result<int>.Failure("Role name 'SuperAdmin' and RoleLevel 1 are reserved exclusively for the system Super Administrator.");

        var exists = await _context.Role.AnyAsync(r =>
            r.CompanyId == companyId &&
            r.BranchId == branchId &&
            r.PlantId == plantId &&
            r.RoleName.ToLower() == normalizedName.ToLower() &&
            !r.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A role with this name already exists for this scope.");

        var entity = new AccessControlRole
        {
            CompanyId = companyId,
            BranchId = branchId,
            PlantId = plantId,
            RoleName = normalizedName,
            RoleLevel = request.Dto.RoleLevel,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Role.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Role created successfully.");
    }
}
