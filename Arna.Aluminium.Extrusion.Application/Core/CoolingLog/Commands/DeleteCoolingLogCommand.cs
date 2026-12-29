using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;

public record DeleteCoolingLogCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteCoolingLogCommandHandler : IRequestHandler<DeleteCoolingLogCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public DeleteCoolingLogCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteCoolingLogCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.CoolingLog.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Cooling log not found.");
        if (_guardService != null)
        {
            var cap = await _guardService.GetCoolingLogCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete) return Result.Failure(cap.ActionLockReason ?? "Cooling log cannot be deleted.");
        }
        if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
            return Result.Failure("Cannot delete cooling log because it is already completed.");
        var parentOpStatusId = await _context.ProductionOperation.AsNoTracking()
            .Where(op => op.Id == entity.ProductionOperationId && !op.IsDelete)
            .Select(op => (int?)op.StatusId)
            .FirstOrDefaultAsync(cancellationToken);
        var parentStatus = parentOpStatusId.HasValue
            ? await _context.StatusMaster.AsNoTracking()
                .Where(st => st.Id == parentOpStatusId.Value)
                .Select(st => new { st.StatusCode, st.StatusName })
                .FirstOrDefaultAsync(cancellationToken)
            : null;
        if (parentStatus?.StatusCode is "COMPLETED" or "CANCELLED")
            return Result.Failure($"Cannot delete cooling log because parent production operation is '{parentStatus.StatusName}'.");

        bool hasStretching = await _context.StretchingLog.AsNoTracking()
            .AnyAsync(s => s.ExtrusionRunId == entity.ExtrusionRunId && !s.IsDelete, cancellationToken);
        if (hasStretching)
            return Result.Failure("Cannot delete cooling log because stretching has already been recorded for this extrusion run.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await OperationSyncHelper.RecalculateAfterLogChangeAsync(_context, entity.ProductionOperationId, entity.UpdatedBy ?? 1, cancellationToken);
        return Result.Success("Cooling log deleted successfully.");
    }
}
