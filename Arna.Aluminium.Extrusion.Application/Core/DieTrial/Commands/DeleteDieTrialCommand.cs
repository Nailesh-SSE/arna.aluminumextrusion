using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;

public record DeleteDieTrialCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteDieTrialCommandHandler : IRequestHandler<DeleteDieTrialCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteDieTrialCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteDieTrialCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.DieTrial
            .FirstOrDefaultAsync(d => d.Id == request.Id && !d.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Die Trial record not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetDieTrialCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? "Cannot delete this Die Trial record.");
        }

        var trialStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.ResultStatusId && !s.IsDelete)
            .Select(s => new { s.StatusCode, s.StatusName })
            .FirstOrDefaultAsync(cancellationToken);
        if (entity.RecoveryToken != null || trialStatus?.StatusCode is "APPROVED" or "PASS" or "BROKEN" or "FAIL" or "CANCELLED")
            return Result.Failure($"Cannot delete Die Trial because its outcome is '{trialStatus?.StatusName}'.");

        var hasRetest = await _context.DieTrial.AsNoTracking()
            .AnyAsync(t => t.RetestOfDieTrialId == request.Id && !t.IsDelete, cancellationToken);
        if (hasRetest)
            return Result.Failure("Cannot delete this trial because a subsequent retest trial references it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
