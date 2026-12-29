using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;

public record DeleteProcessRouteMasterCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProcessRouteMasterCommandHandler : IRequestHandler<DeleteProcessRouteMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProcessRouteMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProcessRouteMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProcessRouteMaster
            .FirstOrDefaultAsync(r => r.Id == request.Id && !r.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Process Route not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        // Also soft-delete all child route steps
        var steps = await _context.ProcessRouteStep
            .Where(s => s.ProcessRouteMasterId == request.Id && !s.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var step in steps)
        {
            step.IsDelete = true;
            step.IsActive = false;
            step.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
            step.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Process Route and its steps deleted successfully.");
    }
}
