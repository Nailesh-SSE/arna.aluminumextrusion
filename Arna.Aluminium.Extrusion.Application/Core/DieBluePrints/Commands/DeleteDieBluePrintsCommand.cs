using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;

public record DeleteDieBluePrintsCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteDieBluePrintsCommandHandler : IRequestHandler<DeleteDieBluePrintsCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteDieBluePrintsCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteDieBluePrintsCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.DieBluePrints
            .FirstOrDefaultAsync(d => d.Id == request.Id && !d.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Die Blueprint record not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetDieBluePrintsCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? "Cannot delete Die Blueprint because downstream Die Preparation is no longer Pending.");
        }

        var bpStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId && !s.IsDelete)
            .Select(s => new { s.StatusCode, s.StatusName })
            .FirstOrDefaultAsync(cancellationToken);
        if (bpStatus?.StatusCode is "COMPLETED" or "APPROVED" or "CANCELLED")
            return Result.Failure($"Cannot delete Die Blueprint because it is in '{bpStatus.StatusName}' status.");

        var hasPreparation = await _context.DiePreparation.AsNoTracking()
            .AnyAsync(p => !p.IsDelete && p.BranchId == entity.BranchId &&
                ((entity.DieId.HasValue && entity.DieId.Value > 0 && p.DieId == entity.DieId.Value) ||
                 (!string.IsNullOrWhiteSpace(entity.DevelopmentNo) && p.ProofReference == entity.DevelopmentNo)),
                cancellationToken);
        if (hasPreparation)
            return Result.Failure("Cannot delete Die Blueprint because it is referenced by a Die Preparation record.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
