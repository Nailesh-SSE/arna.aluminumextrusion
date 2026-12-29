using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;

public class DeleteRoleCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int DeletedBy { get; set; } = 1;

    public DeleteRoleCommand() { }
    public DeleteRoleCommand(int id, int deletedBy = 1)
    {
        Id = id;
        DeletedBy = deletedBy;
    }
}

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteRoleCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == 1)
            return Result.Failure("The default Super Administrator system role cannot be deleted.");

        var entity = await _context.Role.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Role not found.");

        var now = DateTime.Now;
        var updater = request.DeletedBy > 0 ? request.DeletedBy : 1;

        // Cascade soft delete all user-role mappings for this role
        var usersInRole = await _context.UsersInRole
            .Where(ur => ur.RoleId == request.Id && !ur.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var ur in usersInRole)
        {
            ur.IsDelete = true;
            ur.IsActive = false;
            ur.UpdatedBy = updater;
            ur.UpdatedOn = now;
        }

        // Soft delete the role
        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = updater;
        entity.UpdatedOn = now;

        // Also soft delete associated form rule permissions for this role
        var permissions = await _context.FormRulesPermission
            .Where(p => p.RoleId == request.Id && !p.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var perm in permissions)
        {
            perm.IsDelete = true;
            perm.IsActive = false;
            perm.UpdatedBy = updater;
            perm.UpdatedOn = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Role deleted successfully.");
    }
}
