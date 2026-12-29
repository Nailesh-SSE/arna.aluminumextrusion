using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public record UpdateProductionOperationCommand(UpdateProductionOperationDto Dto) : IRequest<Result>;

public class UpdateProductionOperationCommandHandler : IRequestHandler<UpdateProductionOperationCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public UpdateProductionOperationCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(UpdateProductionOperationCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.ProductionOperation.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production operation not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetProductionOperationCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit)
                return Result.Failure(cap.ActionLockReason ?? "Cannot edit Production Operation because execution has started.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus == "COMPLETED" || currentStatus == "CANCELLED")
            return Result.Failure($"Cannot edit Production Operation because it is already {currentStatus}.");

        bool hasExecution = await StageAutoGenerationHelper.IsOperationExecutionStartedAsync(_context, entity.Id, cancellationToken);
        if (hasExecution)
            return Result.Failure("Cannot edit Production Operation because shop-floor execution has already started.");

        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ProductionOrderItemId = dto.ProductionOrderItemId;
        entity.ProcessRouteStepId = dto.ProcessRouteStepId;
        entity.SequenceNo = dto.SequenceNo;
        entity.ProcessId = dto.ProcessId;
        entity.MachineId = dto.MachineId > 0 ? dto.MachineId : null;
        entity.StatusId = dto.StatusId;
        entity.PlannedStart = dto.PlannedStart;
        entity.PlannedEnd = dto.PlannedEnd;
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        var existingOps = await _context.ProductionOperationOperator
            .Where(o => o.ProductionOperationId == entity.Id && !o.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var ex in existingOps)
        {
            ex.IsDelete = true;
            ex.IsActive = false;
            ex.UpdatedBy = userId;
            ex.UpdatedOn = DateTime.UtcNow;
        }

        foreach (var op in dto.Operators)
        {
            if (op.UserId <= 0) continue;
            _context.ProductionOperationOperator.Add(new ProductionOperationOperator
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                ProductionOperationId = entity.Id,
                UserId = op.UserId,
                RoleType = string.IsNullOrWhiteSpace(op.RoleType) ? "PRIMARY_OPERATOR" : op.RoleType.Trim(),
                StartTime = op.StartTime,
                EndTime = op.EndTime,
                IsActive = op.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
        await OperationSyncHelper.SyncJobCardsFromOperationAsync(_context, entity.Id, entity.StatusId, userId, cancellationToken);
        await StageAutoGenerationHelper.CascadeFromProductionOperationAsync(_context, entity.Id, entity.IsActive, false, userId, cancellationToken);
        return Result.Success("Production operation updated successfully.");
    }
}
