using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;

public class DeleteUsersInRoleCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int DeletedBy { get; set; } = 1;

    public DeleteUsersInRoleCommand() { }
    public DeleteUsersInRoleCommand(int id, int deletedBy = 1)
    {
        Id = id;
        DeletedBy = deletedBy;
    }
}

public class DeleteUsersInRoleCommandHandler : IRequestHandler<DeleteUsersInRoleCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteUsersInRoleCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteUsersInRoleCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.UsersInRole.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Mapping not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("User mapping removed successfully.");
    }
}
