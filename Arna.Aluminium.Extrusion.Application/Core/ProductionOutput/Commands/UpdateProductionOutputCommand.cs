using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Commands;

public record UpdateProductionOutputCommand(UpdateProductionOutputDto Dto) : IRequest<Result>;

public class UpdateProductionOutputCommandHandler : IRequestHandler<UpdateProductionOutputCommand, Result>
{
    private readonly IApplicationDbContext _context;
    public UpdateProductionOutputCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProductionOutputCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await _context.ProductionOutput.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, ct);
            if (entity == null) return Result.Failure("Production output not found.");

            var currentStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == entity.StatusId)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(ct);
            if (currentStatus == "POSTED")
                return Result.Failure("Cannot edit Production Output after it has been POSTED.");

            decimal rejQty = dto.RejectedQuantity ?? 0m;
            if (rejQty < 0m)
                return Result.Failure("Rejected quantity cannot be negative.");

            if (rejQty > 0m && (!dto.ReasonCodeId.HasValue || dto.ReasonCodeId.Value <= 0))
                return Result.Failure("Reason Code is required when logging rejected quantity.");

            var timingCheck = await ProductionExecutionDateHelper.ValidateOutputOrRejectionAgainstCuttingAsync(_context, dto.ProductionOperationId, dto.ProductionBatchId, dto.Quantity + rejQty, dto.OutputDateTime, entity.Id, null, "Production Output", ct);
            if (!timingCheck.IsSuccess) return timingCheck;

            var finalCheck = await OperationSyncHelper.ValidateFinalConfirmationAsync(_context, dto.ProductionOperationId, dto.IsFinalConfirmation, dto.AllowShortageClosure, dto.ShortageClosureReason, dto.Quantity + rejQty, ct);
            if (!finalCheck.IsSuccess) return finalCheck;

            int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
            entity.BranchId = dto.BranchId;
            entity.PlantId = dto.PlantId;
            entity.ProductionBatchId = dto.ProductionBatchId;
            entity.ProductionOperationId = dto.ProductionOperationId;
            entity.OperatorUserId = dto.OperatorUserId > 0 ? dto.OperatorUserId : (entity.OperatorUserId ?? userId);
            entity.Quantity = dto.Quantity;
            entity.UomId = dto.UomId;
            entity.Weight = dto.Weight >= 0 ? dto.Weight : 0;
            entity.OutputDateTime = dto.OutputDateTime;
            entity.WarehouseLocationId = dto.WarehouseLocationId > 0 ? dto.WarehouseLocationId : null;
            entity.StatusId = dto.StatusId;
            entity.IsActive = dto.IsActive;
            entity.UpdatedBy = userId;
            entity.UpdatedOn = DateTime.UtcNow;

            bool isQualityHold = false;
            Domain.Entities.Core.ProductionRejection? createdRejection = null;
            if (rejQty > 0m)
            {
                var disposition = string.IsNullOrWhiteSpace(dto.DispositionType) ? "SCRAP" : dto.DispositionType.Trim().ToUpperInvariant();
                isQualityHold = string.Equals(disposition, "QUALITY_HOLD", StringComparison.OrdinalIgnoreCase);
                createdRejection = new Domain.Entities.Core.ProductionRejection
                {
                    BranchId = entity.BranchId,
                    PlantId = entity.PlantId,
                    ProductionBatchId = entity.ProductionBatchId,
                    ProductionOperationId = entity.ProductionOperationId,
                    OperatorUserId = userId,
                    ReasonCodeId = dto.ReasonCodeId!.Value,
                    RejectedQuantity = rejQty,
                    UomId = entity.UomId,
                    RejectedWeight = dto.RejectedWeight is > 0m ? dto.RejectedWeight.Value : 0m,
                    RejectionDateTime = dto.OutputDateTime,
                    DispositionType = disposition,
                    Remarks = dto.RejectionRemarks?.Trim(),
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = userId,
                    UpdatedOn = DateTime.UtcNow
                };
                _context.ProductionRejection.Add(createdRejection);
            }

            await _context.SaveChangesAsync(ct);

            if (createdRejection != null)
            {
                await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                    _context,
                    Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.ProductionRejection,
                    Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionRejection,
                    createdRejection.Id, $"REJ-#{createdRejection.Id}", null, createdRejection.Remarks,
                    createdRejection.BranchId, createdRejection.PlantId, userId,
                    isQualityHold
                        ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Hold
                        : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection,
                    ct);
            }
            await OperationSyncHelper.SyncOperationAndJobCardAsync(
                _context,
                new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, null, entity.OutputDateTime, entity.OutputDateTime, null, true, dto.AllowShortageClosure, dto.ShortageClosureReason, isQualityHold),
                ct);

            var updatedStatusCode = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == entity.StatusId && !s.IsDelete)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(ct);
            if (entity.Quantity > 0 && (dto.IsFinalConfirmation || updatedStatusCode is "POSTED" or "COMPLETED"))
            {
                var wipResult = await new WipAndTraceability.Commands.CreateWipBatchFromOutputCommandHandler(_context)
                    .Handle(new WipAndTraceability.Commands.CreateWipBatchFromOutputCommand(
                        new CreateWipFromOutputDto
                        {
                            ProductionOutputId = entity.Id,
                            WarehouseLocationId = entity.WarehouseLocationId,
                            RequestKey = Guid.NewGuid()
                        },
                        entity.BranchId,
                        entity.PlantId,
                        userId), ct);
                if (!wipResult.IsSuccess) return wipResult;
            }

            return Result.Success(rejQty > 0m ? "Production output & rejection recorded successfully." : "Production output updated successfully.");
        }, cancellationToken);
    }
}

