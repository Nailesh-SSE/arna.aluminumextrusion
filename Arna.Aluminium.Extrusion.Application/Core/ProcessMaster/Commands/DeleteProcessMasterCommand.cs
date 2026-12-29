using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;

public record DeleteProcessMasterCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProcessMasterCommandHandler : IRequestHandler<DeleteProcessMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProcessMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProcessMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProcessMaster
            .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Process not found.");

        var hasMachines = await _context.MachineProcessMapping
            .AnyAsync(m => m.ProcessId == request.Id && !m.IsDelete, cancellationToken);

        if (hasMachines)
            return Result.Failure("Cannot delete Process as machines are mapped to it.");

        var hasRouteSteps = await _context.ProcessRouteStep
            .AnyAsync(s => s.ProcessId == request.Id && !s.IsDelete, cancellationToken);

        if (hasRouteSteps)
            return Result.Failure("Cannot delete Process as route steps use it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Process deleted successfully.");
    }
}
