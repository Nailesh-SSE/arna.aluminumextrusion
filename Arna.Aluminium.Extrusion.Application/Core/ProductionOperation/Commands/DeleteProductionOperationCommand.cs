using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public record DeleteProductionOperationCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProductionOperationCommandHandler : IRequestHandler<DeleteProductionOperationCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public DeleteProductionOperationCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteProductionOperationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProductionOperation.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production operation not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetProductionOperationCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? "Cannot delete Production Operation because execution has started.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus is "COMPLETED" or "CANCELLED")
            return Result.Failure($"Cannot delete Production Operation because its status is {currentStatus}.");

        bool hasStarted = await StageAutoGenerationHelper.IsOperationExecutionStartedAsync(_context, entity.Id, cancellationToken);
        if (hasStarted)
            return Result.Failure("Cannot delete Production Operation because shop-floor execution has already started.");

        int userId = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await StageAutoGenerationHelper.CascadeFromProductionOperationAsync(_context, entity.Id, false, true, userId, cancellationToken);
        return Result.Success("Production operation deleted successfully.");
    }
}
