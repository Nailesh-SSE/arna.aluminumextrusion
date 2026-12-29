using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Commands;

public record DeleteBilletHeatingChargeCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteBilletHeatingChargeCommandHandler : IRequestHandler<DeleteBilletHeatingChargeCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public DeleteBilletHeatingChargeCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteBilletHeatingChargeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.BilletHeatingCharge.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Billet heating charge not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetBilletHeatingCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete) return Result.Failure(cap.ActionLockReason ?? "Billet heating charge cannot be deleted.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus != "DRAFT")
            return Result.Failure($"Only Heating Charges in DRAFT status can be deleted (current status: {currentStatus}).");

        bool usedInRun = await _context.ExtrusionRunItem.AnyAsync(
            ri => !ri.IsDelete && _context.BilletHeatingChargeItem.Any(ci => ci.Id == ri.BilletHeatingChargeItemId && ci.BilletHeatingChargeId == entity.Id && !ci.IsDelete),
            cancellationToken);
        if (usedInRun)
            return Result.Failure("Cannot delete Heating Charge because its heated billets are already linked to an Extrusion Run.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await OperationSyncHelper.RecalculateAfterLogChangeAsync(_context, entity.ProductionOperationId, entity.UpdatedBy ?? 1, cancellationToken);
        return Result.Success("Billet heating charge deleted successfully.");
    }
}
