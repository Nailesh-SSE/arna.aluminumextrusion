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

namespace Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;

public record UpdateCoolingLogCommand(UpdateCoolingLogDto Dto) : IRequest<Result>;

public class UpdateCoolingLogCommandHandler : IRequestHandler<UpdateCoolingLogCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public UpdateCoolingLogCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(UpdateCoolingLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.CoolingLog.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Cooling log not found.");
        if (_guardService != null)
        {
            var cap = await _guardService.GetCoolingLogCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit) return Result.Failure(cap.ActionLockReason ?? "Cooling log cannot be edited.");
        }
        if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
            return Result.Failure("Cannot edit cooling log because it is already completed.");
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
            return Result.Failure($"Cannot edit cooling log because parent production operation is '{parentStatus.StatusName}'.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateCoolingAgainstExtrusionAsync(_context, dto.ExtrusionRunId, dto.ExtrusionRunItemId, dto.StartTime, dto.EndTime, dto.CooledWeight, entity.Id, cancellationToken);
        if (!seqCheck.IsSuccess) return seqCheck;

        var finalCheck = await OperationSyncHelper.ValidateFinalConfirmationAsync(_context, dto.ProductionOperationId, dto.IsFinalConfirmation, dto.AllowShortageClosure, dto.ShortageClosureReason, null, cancellationToken);
        if (!finalCheck.IsSuccess) return finalCheck;

        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var (claimRes, isSupervisor) = await OperationSyncHelper.ValidateWorkerClaimAsync(_context, entity.ClaimedByUserId, userId, cancellationToken);
        if (!claimRes.IsSuccess) return claimRes;

        _context.SetRowVersionOriginalValue(entity, dto.RowVersion);

        var previousRemark = entity.Remarks;
        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.ExtrusionRunId = dto.ExtrusionRunId;
        entity.ExtrusionRunItemId = dto.ExtrusionRunItemId;
        entity.MachineId = dto.MachineId > 0 ? dto.MachineId : null;
        entity.OperatorUserId = !isSupervisor ? userId : (dto.OperatorUserId > 0 ? dto.OperatorUserId : userId);
        entity.ClaimedByUserId ??= userId;
        entity.ClaimedAtUtc ??= DateTime.UtcNow;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.CoolingMethod = dto.CoolingMethod?.Trim();
        entity.InputTemperature = dto.InputTemperature;
        entity.OutputTemperature = dto.OutputTemperature;
        entity.CoolingMedium = dto.CoolingMedium?.Trim();
        entity.Remarks = dto.Remarks?.Trim();
        entity.TargetCoolingExitTemperature = dto.TargetCoolingExitTemperature;
        entity.TargetCoolingRate = dto.TargetCoolingRate;
        entity.ActualCoolingRate = dto.ActualCoolingRate;
        entity.FlowRate = dto.FlowRate;
        entity.CooledWeight = dto.CooledWeight;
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
            return Result.Failure("This cooling log was modified or claimed by another worker. Please refresh.");
        }

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.CoolingLog,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.CoolingLog,
            entity.Id, $"COOL-#{entity.Id}", previousRemark, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        if (entity.EndTime.HasValue || dto.IsFinalConfirmation)
        {
            await StageAutoGenerationHelper.TryGeneratePendingStretchingLogAsync(_context, entity.ExtrusionRunId, userId, cancellationToken);
            await StageAutoGenerationHelper.TryGeneratePendingCoolingLogAsync(_context, entity.ExtrusionRunId, userId, cancellationToken);
        }
        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, entity.MachineId, entity.StartTime, entity.EndTime, null, entity.EndTime.HasValue, dto.AllowShortageClosure, dto.ShortageClosureReason),
            cancellationToken);
        return Result.Success("Cooling log updated successfully.");
    }
}
