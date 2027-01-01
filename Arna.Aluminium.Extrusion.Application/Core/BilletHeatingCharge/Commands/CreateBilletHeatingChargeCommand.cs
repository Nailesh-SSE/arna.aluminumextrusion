using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Commands;

public record CreateBilletHeatingChargeCommand(CreateBilletHeatingChargeDto Dto) : IRequest<Result<int>>;

public class CreateBilletHeatingChargeCommandHandler : IRequestHandler<CreateBilletHeatingChargeCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;
    public CreateBilletHeatingChargeCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateBilletHeatingChargeCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || string.IsNullOrWhiteSpace(dto.ChargeNo) || dto.ProductionOrderId <= 0 || dto.MaterialIssueId <= 0 || dto.FurnaceMachineId <= 0 || dto.OperatorUserId <= 0 || dto.ChargeWeight <= 0 || dto.ChargeWeightUomId <= 0 || dto.StatusId <= 0)
            return Result<int>.Failure("All required heating charge fields must be provided and Charge Weight must be greater than zero.");

        var dateCheck = ProductionExecutionDateHelper.ValidateTimeRange(dto.StartTime, dto.EndTime, "Billet Heating Charge");
        if (!dateCheck.IsSuccess) return Result<int>.Failure(dateCheck.Message);

        string chargeNo = dto.ChargeNo.Trim().ToUpper();
        bool exists = await _context.BilletHeatingCharge.AnyAsync(c => c.BranchId == dto.BranchId && c.PlantId == dto.PlantId && c.ChargeNo.ToUpper() == chargeNo && !c.IsDelete, cancellationToken);
        if (exists) return Result<int>.Failure($"Heating Charge '{chargeNo}' already exists for this plant.");

        if (dto.Items.GroupBy(i => i.MaterialIssueItemId).Any(g => g.Count() > 1))
            return Result<int>.Failure("Duplicate Material Issue lines cannot be added to the same heating charge.");

        bool isIssueActive = await _context.MaterialIssue.AsNoTracking()
            .AnyAsync(m => m.Id == dto.MaterialIssueId && !m.IsDelete && m.IsActive, cancellationToken);
        if (!isIssueActive)
            return Result<int>.Failure("Material Issue is inactive; remaining stock is frozen until it is reactivated.");

        var issueCheck = await ProductionExecutionDateHelper.ValidateHeatingAgainstMaterialIssueAsync(_context, dto.MaterialIssueId, dto.Items, null, cancellationToken);
        if (!issueCheck.IsSuccess) return Result<int>.Failure(issueCheck.Message);

        int? heatingOpId = dto.ProductionOperationId > 0 ? dto.ProductionOperationId : null;
        if (!heatingOpId.HasValue)
        {
            heatingOpId = await (from op in _context.ProductionOperation.AsNoTracking()
                                 join poi in _context.ProductionOrderItem.AsNoTracking() on op.ProductionOrderItemId equals poi.Id
                                 join pm in _context.ProcessMaster.AsNoTracking() on op.ProcessId equals pm.Id
                                 where poi.ProductionOrderId == dto.ProductionOrderId && !op.IsDelete && op.IsActive && !poi.IsDelete
                                 orderby (pm.ProcessCode.Contains("HEAT") || pm.ProcessName.Contains("Heat") ? 0 : 1), op.SequenceNo
                                 select (int?)op.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.BilletHeatingCharge
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ChargeNo = chargeNo,
            ProductionOrderId = dto.ProductionOrderId,
            ProductionOperationId = heatingOpId,
            MaterialIssueId = dto.MaterialIssueId,
            FurnaceMachineId = dto.FurnaceMachineId,
            SupervisorUserId = dto.SupervisorUserId > 0 ? dto.SupervisorUserId : null,
            OperatorUserId = dto.OperatorUserId,
            TargetTemperature = dto.TargetTemperature,
            ActualTemperature = dto.ActualTemperature,
            TargetSoakTimeMinutes = dto.TargetSoakTimeMinutes,
            ActualSoakTimeMinutes = dto.ActualSoakTimeMinutes,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            ChargeWeight = dto.ChargeWeight,
            ChargeWeightUomId = dto.ChargeWeightUomId,
            StatusId = dto.StatusId,
            IsFinalConfirmation = dto.IsFinalConfirmation,
            Remarks = dto.Remarks?.Trim(),
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.BilletHeatingCharge.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.BilletHeatingCharge,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.BilletHeatingCharge,
            entity.Id, entity.ChargeNo, null, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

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

        if (dto.Items.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);

        if (entity.ProductionOperationId is > 0)
        {
            var chargeStatusCode = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == entity.StatusId)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(cancellationToken);
            if (chargeStatusCode != "CANCELLED")
            {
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

                if (chargeStatusCode is "SOAKED" or "COMPLETED")
                    await StageAutoGenerationHelper.TryGeneratePendingExtrusionRunAsync(_context, entity.ProductionOrderId, userId, cancellationToken, _docNoGenerator);
            }
        }

        return Result<int>.Success(entity.Id, "Billet heating charge created successfully.");
    }
}
