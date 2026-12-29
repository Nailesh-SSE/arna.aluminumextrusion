using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;

public record DeleteDiePreparationCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteDiePreparationCommandHandler : IRequestHandler<DeleteDiePreparationCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteDiePreparationCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteDiePreparationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.DiePreparation
            .FirstOrDefaultAsync(d => d.Id == request.Id && !d.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Die Preparation record not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetDiePreparationCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? "Cannot delete Die Preparation because downstream Die Trial is no longer Pending.");
        }

        var prepStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId && !s.IsDelete)
            .Select(s => new { s.StatusCode, s.StatusName })
            .FirstOrDefaultAsync(cancellationToken);
        if (prepStatus?.StatusCode is "COMPLETED" or "TRIAL_READY" or "BROKEN" or "CANCELLED")
            return Result.Failure($"Cannot delete Die Preparation because it is in '{prepStatus.StatusName}' status.");

        var hasTrial = await _context.DieTrial.AsNoTracking()
            .AnyAsync(t => t.DiePreparationId == request.Id && !t.IsDelete, cancellationToken);
        if (hasTrial)
            return Result.Failure("Cannot delete this preparation record because it is referenced by an extrusion trial.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
