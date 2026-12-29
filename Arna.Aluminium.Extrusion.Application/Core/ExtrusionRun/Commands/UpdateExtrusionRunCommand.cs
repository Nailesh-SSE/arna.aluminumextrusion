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

namespace Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Commands;

public record UpdateExtrusionRunCommand(UpdateExtrusionRunDto Dto) : IRequest<Result>;

public class UpdateExtrusionRunCommandHandler : IRequestHandler<UpdateExtrusionRunCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;
    public UpdateExtrusionRunCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateExtrusionRunCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.ExtrusionRun.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Extrusion run not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetExtrusionRunCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit) return Result.Failure(cap.ActionLockReason ?? "Extrusion run is locked.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus == "COMPLETED" || currentStatus == "CANCELLED")
            return Result.Failure($"Cannot edit Extrusion Run '{entity.RunNo}' because its status is {currentStatus}.");

        string runNo = dto.RunNo.Trim().ToUpper();
        bool exists = await _context.ExtrusionRun.AnyAsync(r => r.BranchId == dto.BranchId && r.RunNo.ToUpper() == runNo && r.Id != dto.Id && !r.IsDelete, cancellationToken);
        if (exists) return Result.Failure($"Extrusion Run '{runNo}' already exists.");

        if (dto.Items.GroupBy(i => i.SequenceNo).Any(g => g.Count() > 1))
            return Result.Failure("Sequence numbers within an Extrusion Run must be unique.");

        var targetStatusCode = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == dto.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (targetStatusCode is "RUNNING" or "COMPLETED" || dto.IsFinalConfirmation || dto.Items.Any(i => i.StartTime.HasValue))
        {
            var dieInfo = await _context.DieMaster.AsNoTracking()
                .Where(d => d.Id == dto.DieId && !d.IsDelete)
                .GroupJoin(_context.StatusMaster.AsNoTracking(), d => d.StatusId, s => s.Id, (d, sj) => new { d, sj })
                .SelectMany(x => x.sj.DefaultIfEmpty(), (x, s) => new { x.d.DieCode, x.d.IsActive, StatusCode = s != null ? s.StatusCode : null, StatusName = s != null ? s.StatusName : null })
                .FirstOrDefaultAsync(cancellationToken);
            if (dieInfo == null)
                return Result.Failure("Selected Die was not found.");
            if (!dieInfo.IsActive || dieInfo.StatusCode is "UNDER_WASHING" or "WASHING" or "BROKEN" or "SCRAPPED" or "FAIL")
                return Result.Failure($"Die '{dieInfo.DieCode}' is currently unavailable ({dieInfo.StatusName ?? "Inactive"}). Cannot start Extrusion Run.");
        }

        var seqCheck = await ProductionExecutionDateHelper.ValidateExtrusionAgainstHeatingAsync(_context, dto.Items, entity.Id, cancellationToken);
        if (!seqCheck.IsSuccess) return seqCheck;

        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var (claimRes, isSupervisor) = await OperationSyncHelper.ValidateWorkerClaimAsync(_context, entity.ClaimedByUserId, userId, cancellationToken);
        if (!claimRes.IsSuccess) return claimRes;

        _context.SetRowVersionOriginalValue(entity, dto.RowVersion);

        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.RunNo = runNo;
        entity.PressMachineId = dto.PressMachineId;
        entity.DieId = dto.DieId;
        entity.OperatorUserId = !isSupervisor ? userId : (dto.OperatorUserId > 0 ? dto.OperatorUserId : userId);
        entity.ClaimedByUserId ??= userId;
        entity.ClaimedAtUtc ??= DateTime.UtcNow;
        entity.SupervisorUserId = dto.SupervisorUserId > 0 ? dto.SupervisorUserId : null;
        entity.StatusId = dto.StatusId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.PressBilletDiameter = dto.PressBilletDiameter;
        entity.BilletLengthMm = dto.BilletLengthMm;
        entity.PressExitTemperature = dto.PressExitTemperature;
        entity.IsFinalConfirmation = dto.IsFinalConfirmation;
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        var oldItems = await _context.ExtrusionRunItem.Where(i => i.ExtrusionRunId == entity.Id && !i.IsDelete).ToListAsync(cancellationToken);
        foreach (var o in oldItems) { o.IsDelete = true; o.IsActive = false; o.UpdatedBy = userId; o.UpdatedOn = DateTime.UtcNow; }

        var oldParams = await _context.ExtrusionRunParameter.Where(p => p.ExtrusionRunId == entity.Id && !p.IsDelete).ToListAsync(cancellationToken);
        foreach (var p in oldParams) { p.IsDelete = true; p.IsActive = false; p.UpdatedBy = userId; p.UpdatedOn = DateTime.UtcNow; }

        foreach (var it in dto.Items.Where(i => i.BilletHeatingChargeItemId > 0))
        {
            _context.ExtrusionRunItem.Add(new ExtrusionRunItem
            {
                ExtrusionRunId = entity.Id,
                BilletHeatingChargeItemId = it.BilletHeatingChargeItemId,
                SequenceNo = it.SequenceNo > 0 ? it.SequenceNo : 1,
                InputWeight = it.InputWeight,
                OutputWeight = it.OutputWeight,
                ButtScrapWeight = it.ButtScrapWeight,
                StatusId = it.StatusId > 0 ? it.StatusId : entity.StatusId,
                StartTime = it.StartTime,
                EndTime = it.EndTime,
                Remarks = it.Remarks?.Trim(),
                IsActive = it.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        foreach (var prm in dto.Parameters.Where(p => !string.IsNullOrWhiteSpace(p.ParameterCode) && p.UomId > 0))
        {
            _context.ExtrusionRunParameter.Add(new ExtrusionRunParameter
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                ExtrusionRunId = entity.Id,
                UomId = prm.UomId,
                ParameterCode = prm.ParameterCode.Trim().ToUpper(),
                TargetValue = prm.TargetValue,
                ActualValue = prm.ActualValue,
                RecordedOn = prm.RecordedOn == default ? DateTime.UtcNow : prm.RecordedOn,
                RecordedByUserId = prm.RecordedByUserId > 0 ? prm.RecordedByUserId : userId,
                IsActive = prm.IsActive,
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
            return Result.Failure("This extrusion run was modified or claimed by another worker. Please refresh.");
        }

        var runStatusCode = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (runStatusCode != "CANCELLED")
        {
            if (runStatusCode == "COMPLETED" || dto.IsFinalConfirmation)
            {
                await StageAutoGenerationHelper.TryGeneratePendingCoolingLogAsync(_context, entity.Id, userId, cancellationToken);
                var poId = await _context.ProductionOperation.AsNoTracking()
                    .Join(_context.ProductionOrderItem.AsNoTracking(), o => o.ProductionOrderItemId, i => i.Id, (o, i) => new { o.Id, i.ProductionOrderId })
                    .Where(x => x.Id == entity.ProductionOperationId)
                    .Select(x => x.ProductionOrderId)
                    .FirstOrDefaultAsync(cancellationToken);
                if (poId > 0)
                    await StageAutoGenerationHelper.TryGeneratePendingExtrusionRunAsync(_context, poId, userId, cancellationToken, _docNoGenerator);
            }

            var minStart = dto.Items.Where(i => i.StartTime.HasValue).Select(i => i.StartTime).Min();
            var maxEnd = dto.Items.Where(i => i.EndTime.HasValue).Select(i => i.EndTime).Max();
            bool anyItemEnded = dto.Items.Any(i => i.EndTime.HasValue);
            await OperationSyncHelper.SyncOperationAndJobCardAsync(
                _context,
                new OperationSyncRequest(
                    entity.ProductionOperationId,
                    dto.IsFinalConfirmation || runStatusCode == "COMPLETED",
                    userId,
                    entity.PressMachineId,
                    minStart,
                    maxEnd,
                    entity.SupervisorUserId,
                    anyItemEnded),
                cancellationToken);
        }

        return Result.Success("Extrusion run updated successfully.");
    }
}
