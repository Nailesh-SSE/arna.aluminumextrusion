using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;

public class UpdateRoleCommand : IRequest<Result>
{
    public UpdateRoleDto Dto { get; set; } = new();

    public UpdateRoleCommand() { }
    public UpdateRoleCommand(UpdateRoleDto dto) => Dto = dto;
}

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateRoleCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Role.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Role not found.");

        if (request.Dto.Id == 1)
        {
            var isUpdaterGlobal = request.Dto.UpdatedBy > 0 && await _context.Users.AsNoTracking()
                .Where(u => u.Id == request.Dto.UpdatedBy && !u.IsDelete && u.IsActive)
                .Select(u => u.IsGlobal)
                .FirstOrDefaultAsync(cancellationToken);

            if (!isUpdaterGlobal)
            {
                return Result.Failure("Only Global Administrators can modify the Super Administrator role.");
            }
        }

        int? branchId = (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value > 0)
            ? request.Dto.BranchId.Value
            : null;

        if (request.Dto.Id != 1 && !branchId.HasValue)
            return Result.Failure("Branch is required. Global scope is reserved exclusively for the system Super Administrator.");

        var exists = await _context.Role.AnyAsync(r =>
            r.BranchId == branchId &&
            r.RoleName.ToLower() == request.Dto.RoleName.Trim().ToLower() &&
            r.Id != request.Dto.Id &&
            !r.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("A role with this name already exists for this scope.");

        entity.BranchId = branchId;
        entity.RoleName = request.Dto.RoleName.Trim();
        entity.RoleLevel = request.Dto.RoleLevel;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Role updated successfully.");
    }
}
