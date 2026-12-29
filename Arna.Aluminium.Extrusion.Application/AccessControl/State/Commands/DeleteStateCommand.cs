using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;

public record DeleteStateCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteStateCommandHandler : IRequestHandler<DeleteStateCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteStateCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteStateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.State.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("State not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("State deleted successfully.");
    }
}
