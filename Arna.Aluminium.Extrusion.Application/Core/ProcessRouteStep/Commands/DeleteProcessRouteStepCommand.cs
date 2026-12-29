using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;

public record DeleteProcessRouteStepCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProcessRouteStepCommandHandler : IRequestHandler<DeleteProcessRouteStepCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProcessRouteStepCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProcessRouteStepCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProcessRouteStep
            .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Route Step not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Route Step deleted successfully.");
    }
}
