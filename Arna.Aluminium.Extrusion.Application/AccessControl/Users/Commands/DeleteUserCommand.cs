using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class DeleteUserCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int DeletedBy { get; set; } = 1;

    public DeleteUserCommand() { }
    public DeleteUserCommand(int id, int deletedBy = 1)
    {
        Id = id;
        DeletedBy = deletedBy;
    }
}

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteUserCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("User not found.");

        // Enforce that only Global Administrators can delete Global user accounts
        if (entity.IsGlobal)
        {
            var isDeleterGlobal = request.DeletedBy > 0 && await _context.Users.AsNoTracking()
                .Where(u => u.Id == request.DeletedBy && !u.IsDelete && u.IsActive)
                .Select(u => u.IsGlobal)
                .FirstOrDefaultAsync(cancellationToken);

            if (!isDeleterGlobal)
            {
                return Result.Failure("Only Global Administrators can delete Global user accounts.");
            }
        }

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("User deleted successfully.");
    }
}
