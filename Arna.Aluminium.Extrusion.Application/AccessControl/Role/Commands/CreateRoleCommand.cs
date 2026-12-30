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
        if (!request.Dto.BranchId.HasValue || request.Dto.BranchId.Value <= 0)
            return Result<int>.Failure("Branch is required. Global scope is reserved exclusively for the system Super Administrator.");

        int branchId = request.Dto.BranchId.Value;

        var normalizedName = request.Dto.RoleName.Trim();
        if (string.Equals(normalizedName, "SuperAdmin", StringComparison.OrdinalIgnoreCase) || request.Dto.RoleLevel <= 1)
            return Result<int>.Failure("Role name 'SuperAdmin' and RoleLevel 1 are reserved exclusively for the system Super Administrator.");

        var exists = await _context.Role.AnyAsync(r =>
            r.BranchId == branchId &&
            r.RoleName.ToLower() == normalizedName.ToLower() &&
            !r.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A role with this name already exists for this scope.");

        var entity = new AccessControlRole
        {
            BranchId = branchId,
            RoleName = request.Dto.RoleName.Trim(),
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
