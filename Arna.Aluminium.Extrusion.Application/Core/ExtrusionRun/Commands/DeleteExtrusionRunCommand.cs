using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Commands;

public record DeleteExtrusionRunCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteExtrusionRunCommandHandler : IRequestHandler<DeleteExtrusionRunCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public DeleteExtrusionRunCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteExtrusionRunCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ExtrusionRun.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Extrusion run not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetExtrusionRunCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete) return Result.Failure(cap.ActionLockReason ?? "Extrusion run cannot be deleted.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus != "DRAFT")
            return Result.Failure($"Only Extrusion Runs in DRAFT status can be deleted (current status: {currentStatus}).");

        bool hasDownstream = await _context.CoolingLog.AnyAsync(c => c.ExtrusionRunId == entity.Id && !c.IsDelete, cancellationToken)
                          || await _context.StretchingLog.AnyAsync(s => s.ExtrusionRunId == entity.Id && !s.IsDelete, cancellationToken);
        if (hasDownstream)
            return Result.Failure("Cannot delete Extrusion Run because Cooling or Stretching logs already reference it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await OperationSyncHelper.RecalculateAfterLogChangeAsync(_context, entity.ProductionOperationId, entity.UpdatedBy ?? 1, cancellationToken);
        return Result.Success("Extrusion run deleted successfully.");
    }
}
