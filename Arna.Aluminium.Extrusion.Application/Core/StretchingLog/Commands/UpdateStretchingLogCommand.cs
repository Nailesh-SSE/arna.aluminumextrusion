using Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Commands;

public record UpdateStretchingLogCommand(UpdateStretchingLogDto Dto) : IRequest<Result>;

public class UpdateStretchingLogCommandHandler : IRequestHandler<UpdateStretchingLogCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public UpdateStretchingLogCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(UpdateStretchingLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.StretchingLog.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Stretching log not found.");
        if (_guardService != null)
        {
            var cap = await _guardService.GetStretchingLogCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit) return Result.Failure(cap.ActionLockReason ?? "Stretching log cannot be edited.");
        }
        if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
            return Result.Failure("Cannot edit stretching log because it is already completed.");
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
            return Result.Failure($"Cannot edit stretching log because parent production operation is '{parentStatus.StatusName}'.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateStretchingAgainstCoolingAsync(_context, dto.ExtrusionRunId, dto.StartTime, dto.EndTime, dto.InputWeight, entity.Id, cancellationToken);
        if (!seqCheck.IsSuccess) return seqCheck;

        var finalCheck = await OperationSyncHelper.ValidateFinalConfirmationAsync(_context, dto.ProductionOperationId, dto.IsFinalConfirmation, dto.AllowShortageClosure, dto.ShortageClosureReason, null, cancellationToken);
        if (!finalCheck.IsSuccess) return finalCheck;
        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var (claimRes, isSupervisor) = await OperationSyncHelper.ValidateWorkerClaimAsync(_context, entity.ClaimedByUserId, userId, cancellationToken);
        if (!claimRes.IsSuccess) return claimRes;

        _context.SetRowVersionOriginalValue(entity, dto.RowVersion);

        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ExtrusionRunId = dto.ExtrusionRunId;
        entity.MachineId = dto.MachineId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.OperatorUserId = !isSupervisor ? userId : (dto.OperatorUserId > 0 ? dto.OperatorUserId : userId);
        entity.ClaimedByUserId ??= userId;
        entity.ClaimedAtUtc ??= DateTime.UtcNow;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.InputLengthMm = dto.InputLengthMm;
        entity.OutputLengthMm = dto.OutputLengthMm;
        entity.StretchPercent = dto.StretchPercent;
        entity.InputWeight = dto.InputWeight;
        entity.OutputWeight = dto.OutputWeight;
        entity.IsFinalConfirmation = dto.IsFinalConfirmation;
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("This stretching log was modified or claimed by another worker. Please refresh.");
        }

        if (entity.EndTime.HasValue)
            await ProductionBatchAutoHelper.EnsureWipBatchForOperationAsync(_context, entity.ProductionOperationId, entity.OutputWeight, userId, cancellationToken);

        if (entity.EndTime.HasValue || dto.IsFinalConfirmation)
        {
            await StageAutoGenerationHelper.TryGeneratePendingCuttingLogAsync(_context, entity.ProductionOperationId, userId, cancellationToken);
            await StageAutoGenerationHelper.TryGeneratePendingStretchingLogAsync(_context, entity.ExtrusionRunId, userId, cancellationToken);
        }

        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, entity.MachineId, entity.StartTime, entity.EndTime, null, entity.EndTime.HasValue, dto.AllowShortageClosure, dto.ShortageClosureReason),
            cancellationToken);

        return Result.Success("Stretching log updated successfully.");
    }
}
