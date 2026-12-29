using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;

public record DeleteMachineCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteMachineCommandHandler : IRequestHandler<DeleteMachineCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteMachineCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteMachineCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Machine
            .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Machine not found.");

        var hasProcessMappings = await _context.MachineProcessMapping
            .AnyAsync(m => m.MachineId == request.Id && !m.IsDelete, cancellationToken);

        if (hasProcessMappings)
            return Result.Failure("Cannot delete Machine as process mappings exist for it.");

        var hasRouteSteps = await _context.ProcessRouteStep
            .AnyAsync(s => s.MachineId == request.Id && !s.IsDelete, cancellationToken);

        if (hasRouteSteps)
            return Result.Failure("Cannot delete Machine as route steps reference it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Machine deleted successfully.");
    }
}
