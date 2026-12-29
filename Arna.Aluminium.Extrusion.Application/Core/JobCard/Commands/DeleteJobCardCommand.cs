using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;

public record DeleteJobCardCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteJobCardCommandHandler : IRequestHandler<DeleteJobCardCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public DeleteJobCardCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteJobCardCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.JobCard.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Job Card not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetJobCardCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? $"Cannot delete Job Card '{entity.JobCardNo}'.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus is "COMPLETED" or "CANCELLED")
            return Result.Failure($"Cannot delete Job Card '{entity.JobCardNo}' because its status is {currentStatus}.");

        bool heatingStarted = await ProductionOperation.Commands.StageAutoGenerationHelper.IsHeatingActuallyStartedAsync(_context, entity.ProductionOrderId, cancellationToken);
        if (heatingStarted)
            return Result.Failure($"Cannot delete Job Card '{entity.JobCardNo}' because Billet Heating has already started.");

        int userId = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await ProductionOperation.Commands.StageAutoGenerationHelper.CascadeFromJobCardAsync(_context, entity.Id, entity.ProductionOrderId, false, true, userId, cancellationToken);
        return Result.Success("Job Card deleted successfully.");
    }
}
