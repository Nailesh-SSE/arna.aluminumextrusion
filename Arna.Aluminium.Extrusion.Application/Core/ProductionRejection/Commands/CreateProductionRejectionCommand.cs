using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRejection.Commands;

public record CreateProductionRejectionCommand(CreateProductionRejectionDto Dto) : IRequest<Result<int>>;

public class CreateProductionRejectionCommandHandler : IRequestHandler<CreateProductionRejectionCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateProductionRejectionCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProductionRejectionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionOperationId <= 0 || dto.ReasonCodeId <= 0 || dto.RejectedQuantity <= 0 || dto.UomId <= 0)
            return Result<int>.Failure("Branch, Plant, Operation, Reason Code, Rejected Quantity (>0), and UOM are required.");

        var eventDt = dto.RejectionDateTime == default ? DateTime.UtcNow : dto.RejectionDateTime;
        var timingCheck = await ProductionExecutionDateHelper.ValidateOutputOrRejectionAgainstCuttingAsync(_context, dto.ProductionOperationId, dto.ProductionBatchId, dto.RejectedQuantity, eventDt, null, null, "Production Rejection", cancellationToken);
        if (!timingCheck.IsSuccess) return Result<int>.Failure(timingCheck.Message);

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.ProductionRejection
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ProductionBatchId = dto.ProductionBatchId > 0 ? dto.ProductionBatchId : null,
            ProductionOperationId = dto.ProductionOperationId,
            OperatorUserId = dto.OperatorUserId > 0 ? dto.OperatorUserId : userId,
            ReasonCodeId = dto.ReasonCodeId,
            RejectedQuantity = dto.RejectedQuantity,
            UomId = dto.UomId,
            RejectedWeight = dto.RejectedWeight >= 0 ? dto.RejectedWeight : 0,
            RejectionDateTime = eventDt,
            DispositionType = string.IsNullOrWhiteSpace(dto.DispositionType) ? "SCRAP" : dto.DispositionType.Trim().ToUpperInvariant(),
            Remarks = dto.Remarks?.Trim(),
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.ProductionRejection.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        bool isQualityHold = string.Equals(entity.DispositionType, "QUALITY_HOLD", StringComparison.OrdinalIgnoreCase);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.ProductionRejection,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionRejection,
            entity.Id, $"REJ-#{entity.Id}", null, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            isQualityHold
                ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Hold
                : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection,
            cancellationToken);
        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, false, userId, null, entity.RejectionDateTime, null, null, false, false, null, isQualityHold),
            cancellationToken);
        return Result<int>.Success(entity.Id, "Production rejection recorded successfully.");
    }
}
