using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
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

namespace Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Commands;

public record UpdateCuttingLogCommand(UpdateCuttingLogDto Dto) : IRequest<Result>;

public class UpdateCuttingLogCommandHandler : IRequestHandler<UpdateCuttingLogCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public UpdateCuttingLogCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(UpdateCuttingLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.CuttingLog.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Cutting log not found.");
        if (_guardService != null)
        {
            var cap = await _guardService.GetCuttingLogCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit) return Result.Failure(cap.ActionLockReason ?? "Cutting log cannot be edited.");
        }
        if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
            return Result.Failure("Cannot edit cutting log because it is already completed.");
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
            return Result.Failure($"Cannot edit cutting log because parent production operation is '{parentStatus.StatusName}'.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateCuttingAgainstBatchesAsync(_context, dto.Items, dto.StartTime, dto.EndTime, entity.Id, cancellationToken);
        if (!seqCheck.IsSuccess) return seqCheck;

        var batchIds = dto.Items.Where(i => i.ProductionBatchId > 0).Select(i => i.ProductionBatchId).Distinct().ToList();
        if (batchIds.Count > 0)
        {
            var batches = await _context.ProductionBatch.AsNoTracking()
                .Where(b => batchIds.Contains(b.Id) && !b.IsDelete)
                .Select(b => new { b.Id, b.BatchNo, b.StatusId })
                .ToListAsync(cancellationToken);

            if (batches.Count != batchIds.Count)
                return Result.Failure("One or more selected Production Batches were not found.");

            var statusIds = batches.Select(b => b.StatusId).Distinct().ToList();
            var statusMap = await _context.StatusMaster.AsNoTracking()
                .Where(s => statusIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => new { s.StatusCode, s.StatusName }, cancellationToken);

            foreach (var b in batches)
            {
                var st = statusMap.TryGetValue(b.StatusId, out var s) ? s : null;
                if (st?.StatusCode is not ("WIP" or "RELEASED"))
                    return Result.Failure($"Production Batch '{b.BatchNo}' is in '{st?.StatusName ?? "Unknown"}' status and is not eligible for cutting (only WIP or Released batches can be cut).");
            }
        }

        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var (claimRes, isSupervisor) = await OperationSyncHelper.ValidateWorkerClaimAsync(_context, entity.ClaimedByUserId, userId, cancellationToken);
        if (!claimRes.IsSuccess) return claimRes;

        _context.SetRowVersionOriginalValue(entity, dto.RowVersion);

        var previousRemark = entity.Remarks;
        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.MachineId = dto.MachineId;
        entity.OperatorUserId = !isSupervisor ? userId : (dto.OperatorUserId is > 0 ? dto.OperatorUserId : (entity.OperatorUserId ?? userId));
        entity.ClaimedByUserId ??= userId;
        entity.ClaimedAtUtc ??= DateTime.UtcNow;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.RequiredLengthMm = dto.RequiredLengthMm;
        entity.IsFinalConfirmation = dto.IsFinalConfirmation;
        entity.Remarks = dto.Remarks?.Trim();
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        var oldItems = await _context.CuttingLogItem.Where(i => i.CuttingLogId == entity.Id && !i.IsDelete).ToListAsync(cancellationToken);
        foreach (var o in oldItems) { o.IsDelete = true; o.IsActive = false; o.UpdatedBy = userId; o.UpdatedOn = DateTime.UtcNow; }

        foreach (var it in dto.Items.Where(i => i.ProductionBatchId > 0))
        {
            _context.CuttingLogItem.Add(new CuttingLogItem
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                CuttingLogId = entity.Id,
                ProductionBatchId = it.ProductionBatchId,
                InputWeight = it.InputWeight,
                OutputLengthMm = it.OutputLengthMm,
                OutputWeight = it.OutputWeight,
                NoOfPieces = it.NoOfPieces > 0 ? it.NoOfPieces : 1,
                Remarks = it.Remarks?.Trim(),
                IsActive = it.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("This cutting log was modified or claimed by another worker. Please refresh.");
        }

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.CuttingLog,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.CuttingLog,
            entity.Id, $"CUT-#{entity.Id}", previousRemark, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        if (entity.EndTime.HasValue || dto.IsFinalConfirmation)
        {
            await StageAutoGenerationHelper.TryGeneratePendingCuttingLogAsync(_context, entity.ProductionOperationId, userId, cancellationToken);
            await StageAutoGenerationHelper.TryGeneratePendingOutputAsync(_context, entity.ProductionOperationId, userId, cancellationToken);
        }

        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, entity.MachineId, entity.StartTime, entity.EndTime, null, entity.EndTime.HasValue),
            cancellationToken);

        return Result.Success("Cutting log updated successfully.");
    }
}
