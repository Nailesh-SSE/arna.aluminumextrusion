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

namespace Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Commands;

public record UpdateBilletHeatingChargeCommand(UpdateBilletHeatingChargeDto Dto) : IRequest<Result>;

public class UpdateBilletHeatingChargeCommandHandler : IRequestHandler<UpdateBilletHeatingChargeCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;
    public UpdateBilletHeatingChargeCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateBilletHeatingChargeCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.BilletHeatingCharge.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Billet heating charge not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetBilletHeatingCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit) return Result.Failure(cap.ActionLockReason ?? "Billet heating charge is locked.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus == "COMPLETED" || currentStatus == "CANCELLED")
            return Result.Failure($"Cannot edit Heating Charge '{entity.ChargeNo}' because its status is {currentStatus}.");

        var dateCheck = ProductionExecutionDateHelper.ValidateTimeRange(dto.StartTime, dto.EndTime, "Billet Heating Charge");
        if (!dateCheck.IsSuccess) return dateCheck;

        string chargeNo = dto.ChargeNo.Trim().ToUpper();
        bool exists = await _context.BilletHeatingCharge.AnyAsync(c => c.BranchId == dto.BranchId && c.PlantId == dto.PlantId && c.ChargeNo.ToUpper() == chargeNo && c.Id != dto.Id && !c.IsDelete, cancellationToken);
        if (exists) return Result.Failure($"Heating Charge '{chargeNo}' already exists for this plant.");

        if (dto.Items.GroupBy(i => i.MaterialIssueItemId).Any(g => g.Count() > 1))
            return Result.Failure("Duplicate Material Issue lines cannot be added to the same heating charge.");

        var issueCheck = await ProductionExecutionDateHelper.ValidateHeatingAgainstMaterialIssueAsync(_context, dto.MaterialIssueId, dto.Items, entity.Id, cancellationToken);
        if (!issueCheck.IsSuccess) return issueCheck;

        if (!entity.ProductionOperationId.HasValue || entity.ProductionOperationId.Value <= 0)
        {
            entity.ProductionOperationId = dto.ProductionOperationId > 0
                ? dto.ProductionOperationId
                : await (from op in _context.ProductionOperation.AsNoTracking()
                         join poi in _context.ProductionOrderItem.AsNoTracking() on op.ProductionOrderItemId equals poi.Id
                         join pm in _context.ProcessMaster.AsNoTracking() on op.ProcessId equals pm.Id
                         where poi.ProductionOrderId == dto.ProductionOrderId && !op.IsDelete && op.IsActive && !poi.IsDelete
                         orderby (pm.ProcessCode.Contains("HEAT") || pm.ProcessName.Contains("Heat") ? 0 : 1), op.SequenceNo
                         select (int?)op.Id)
                    .FirstOrDefaultAsync(cancellationToken);
        }

        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var (claimRes, isSupervisor) = await OperationSyncHelper.ValidateWorkerClaimAsync(_context, entity.ClaimedByUserId, userId, cancellationToken);
        if (!claimRes.IsSuccess) return claimRes;

        _context.SetRowVersionOriginalValue(entity, dto.RowVersion);

        var previousRemark = entity.Remarks;
        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ChargeNo = chargeNo;
        entity.ProductionOrderId = dto.ProductionOrderId;
        entity.MaterialIssueId = dto.MaterialIssueId;
        entity.FurnaceMachineId = dto.FurnaceMachineId;
        entity.SupervisorUserId = dto.SupervisorUserId > 0 ? dto.SupervisorUserId : null;
        entity.OperatorUserId = !isSupervisor ? userId : (dto.OperatorUserId > 0 ? dto.OperatorUserId : userId);
        entity.ClaimedByUserId ??= userId;
        entity.ClaimedAtUtc ??= DateTime.UtcNow;
        entity.TargetTemperature = dto.TargetTemperature;
        entity.ActualTemperature = dto.ActualTemperature;
        entity.TargetSoakTimeMinutes = dto.TargetSoakTimeMinutes;
        entity.ActualSoakTimeMinutes = dto.ActualSoakTimeMinutes;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.ChargeWeight = dto.ChargeWeight;
        entity.ChargeWeightUomId = dto.ChargeWeightUomId;
        entity.StatusId = dto.StatusId;
        entity.IsFinalConfirmation = dto.IsFinalConfirmation;
        entity.Remarks = dto.Remarks?.Trim();
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        var existingItems = await _context.BilletHeatingChargeItem.Where(i => i.BilletHeatingChargeId == entity.Id && !i.IsDelete).ToListAsync(cancellationToken);
        foreach (var ex in existingItems)
        {
            ex.IsDelete = true;
            ex.IsActive = false;
            ex.UpdatedBy = userId;
            ex.UpdatedOn = DateTime.UtcNow;
        }

        foreach (var it in dto.Items.Where(i => i.MaterialIssueItemId > 0))
        {
            _context.BilletHeatingChargeItem.Add(new BilletHeatingChargeItem
            {
                BilletHeatingChargeId = entity.Id,
                MaterialIssueItemId = it.MaterialIssueItemId,
                RawMaterialLotId = it.RawMaterialLotId,
                AllocatedQuantity = it.AllocatedQuantity > 0 ? it.AllocatedQuantity : 1,
                AllocatedUomId = it.AllocatedUomId > 0 ? it.AllocatedUomId : entity.ChargeWeightUomId,
                HeatedQuantity = it.HeatedQuantity > 0 ? it.HeatedQuantity : (it.AllocatedQuantity > 0 ? it.AllocatedQuantity : 1),
                HeatedUomId = it.HeatedUomId > 0 ? it.HeatedUomId : entity.ChargeWeightUomId,
                NoOfBillets = it.NoOfBillets > 0 ? it.NoOfBillets : 1,
                BilletDiameter = it.BilletDiameter,
                BilletLength = it.BilletLength,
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
            return Result.Failure("This heating charge was modified or claimed by another worker. Please refresh.");
        }

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.BilletHeatingCharge,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.BilletHeatingCharge,
            entity.Id, entity.ChargeNo, previousRemark, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        if (entity.ProductionOperationId is > 0)
        {
            var chargeStatusCode = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == entity.StatusId)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(cancellationToken);
            if (chargeStatusCode != "CANCELLED")
            {
                if (chargeStatusCode is "SOAKED" or "COMPLETED")
                {
                    await StageAutoGenerationHelper.TryGeneratePendingExtrusionRunAsync(_context, entity.ProductionOrderId, userId, cancellationToken, _docNoGenerator);
                    await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(_context, entity.ProductionOrderId, userId, cancellationToken, _docNoGenerator);
                }

                await OperationSyncHelper.SyncOperationAndJobCardAsync(
                    _context,
                    new OperationSyncRequest(
                        entity.ProductionOperationId.Value,
                        dto.IsFinalConfirmation || chargeStatusCode == "COMPLETED",
                        userId,
                        entity.FurnaceMachineId,
                        entity.StartTime,
                        entity.EndTime,
                        entity.SupervisorUserId,
                        entity.EndTime.HasValue),
                    cancellationToken);
            }
        }

        return Result.Success("Billet heating charge updated successfully.");
    }
}
