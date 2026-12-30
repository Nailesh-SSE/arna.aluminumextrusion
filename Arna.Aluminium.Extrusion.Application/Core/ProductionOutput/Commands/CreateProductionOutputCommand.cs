using Microsoft.EntityFrameworkCore;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Commands;

public record CreateProductionOutputCommand(CreateProductionOutputDto Dto) : IRequest<Result<int>>;

public class CreateProductionOutputCommandHandler : IRequestHandler<CreateProductionOutputCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateProductionOutputCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProductionOutputCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionBatchId <= 0 || dto.ProductionOperationId <= 0 || dto.Quantity <= 0 || dto.UomId <= 0 || dto.StatusId <= 0)
            return Result<int>.Failure("Branch, Plant, Batch, Operation, Quantity (>0), UOM, and Status are required.");

        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var eventDt = dto.OutputDateTime == default ? DateTime.UtcNow : dto.OutputDateTime;
            var timingCheck = await ProductionExecutionDateHelper.ValidateOutputOrRejectionAgainstCuttingAsync(_context, dto.ProductionOperationId, dto.ProductionBatchId, dto.Quantity, eventDt, null, null, "Production Output", ct);
            if (!timingCheck.IsSuccess) return Result<int>.Failure(timingCheck.Message);

            var finalCheck = await OperationSyncHelper.ValidateFinalConfirmationAsync(_context, dto.ProductionOperationId, dto.IsFinalConfirmation, dto.AllowShortageClosure, dto.ShortageClosureReason, dto.Quantity, ct);
            if (!finalCheck.IsSuccess) return Result<int>.Failure(finalCheck.Message);

            int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
            var entity = new Domain.Entities.Core.ProductionOutput
            {
                BranchId = dto.BranchId,
                PlantId = dto.PlantId,
                ProductionBatchId = dto.ProductionBatchId,
                ProductionOperationId = dto.ProductionOperationId,
                OperatorUserId = dto.OperatorUserId > 0 ? dto.OperatorUserId : userId,
                Quantity = dto.Quantity,
                UomId = dto.UomId,
                Weight = dto.Weight >= 0 ? dto.Weight : 0,
                OutputDateTime = eventDt,
                WarehouseLocationId = dto.WarehouseLocationId > 0 ? dto.WarehouseLocationId : null,
                StatusId = dto.StatusId,
                IsActive = dto.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            };

            _context.ProductionOutput.Add(entity);
            await _context.SaveChangesAsync(ct);
            await OperationSyncHelper.SyncOperationAndJobCardAsync(
                _context,
                new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, null, entity.OutputDateTime, entity.OutputDateTime, null, true, dto.AllowShortageClosure, dto.ShortageClosureReason),
                ct);

            // Automatic downstream entry: create initial WIPBatch + WIPTransaction once accepted output is confirmed/posted
            var outStatusCode = await _context.StatusMaster.AsNoTracking()
                .Where(status => status.Id == entity.StatusId && !status.IsDelete)
                .Select(status => status.StatusCode)
                .FirstOrDefaultAsync(ct);
            if (entity.Quantity > 0 && (dto.IsFinalConfirmation || outStatusCode is "POSTED" or "COMPLETED"))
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
                if (!wipResult.IsSuccess) return Result<int>.Failure(wipResult.Message, wipResult.ErrorCode);
            }

            return Result<int>.Success(entity.Id, "Production output recorded successfully.");
        }, cancellationToken);
    }
}


