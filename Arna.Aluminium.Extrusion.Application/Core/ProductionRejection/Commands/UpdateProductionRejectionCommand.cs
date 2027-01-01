using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRejection.Commands;

public record UpdateProductionRejectionCommand(UpdateProductionRejectionDto Dto) : IRequest<Result>;

public class UpdateProductionRejectionCommandHandler : IRequestHandler<UpdateProductionRejectionCommand, Result>
{
    private readonly IApplicationDbContext _context;
    public UpdateProductionRejectionCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProductionRejectionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.ProductionRejection.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production rejection not found.");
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
            return Result.Failure($"Cannot edit production rejection because parent production operation is '{parentStatus.StatusName}'.");

        var timingCheck = await ProductionExecutionDateHelper.ValidateOutputOrRejectionAgainstCuttingAsync(_context, dto.ProductionOperationId, dto.ProductionBatchId, dto.RejectedQuantity, dto.RejectionDateTime, null, entity.Id, "Production Rejection", cancellationToken);
        if (!timingCheck.IsSuccess) return timingCheck;

        var previousRemark = entity.Remarks;
        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ProductionBatchId = dto.ProductionBatchId > 0 ? dto.ProductionBatchId : null;
        entity.ProductionOperationId = dto.ProductionOperationId;
        if (dto.OperatorUserId.HasValue && dto.OperatorUserId.Value > 0) entity.OperatorUserId = dto.OperatorUserId;
        else if (!entity.OperatorUserId.HasValue) entity.OperatorUserId = userId;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.RejectedQuantity = dto.RejectedQuantity;
        entity.UomId = dto.UomId;
        entity.RejectedWeight = dto.RejectedWeight >= 0 ? dto.RejectedWeight : 0;
        entity.RejectionDateTime = dto.RejectionDateTime;
        entity.DispositionType = string.IsNullOrWhiteSpace(dto.DispositionType) ? "SCRAP" : dto.DispositionType.Trim().ToUpperInvariant();
        entity.Remarks = dto.Remarks?.Trim();
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        bool isQualityHold = string.Equals(entity.DispositionType, "QUALITY_HOLD", StringComparison.OrdinalIgnoreCase);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.ProductionRejection,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionRejection,
            entity.Id, $"REJ-#{entity.Id}", previousRemark, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            isQualityHold
                ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Hold
                : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection,
            cancellationToken);
        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, false, userId, null, entity.RejectionDateTime, null, null, false, false, null, isQualityHold),
            cancellationToken);
        return Result.Success("Production rejection updated successfully.");
    }
}
