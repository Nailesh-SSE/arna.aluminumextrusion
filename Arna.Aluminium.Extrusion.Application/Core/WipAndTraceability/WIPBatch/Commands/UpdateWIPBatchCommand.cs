using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;

public record UpdateWIPBatchCommand(WIPBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateWIPBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateWIPBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateWIPBatchCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var entity = await context.WIPBatch
            .FirstOrDefaultAsync(e => e.Id == dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("WIPBatch record not found in your scope.");

        // Ledger integrity: block direct mutation of posted balances, status, or source lineage
        if (dto.Quantity != entity.Quantity || dto.Weight != entity.Weight)
            return Result<int>.Failure("WIP quantity and weight cannot be overwritten directly. Use a transfer, split, consumption, or reversal workflow.");

        if (dto.StatusId != entity.StatusId)
            return Result<int>.Failure("WIP status cannot be changed directly through CRUD. Use the lifecycle workflow command.");

        if (dto.ProductionBatchId != entity.ProductionBatchId ||
            dto.ProductionOperationId != entity.ProductionOperationId ||
            dto.ProductionOutputId != entity.ProductionOutputId ||
            dto.ProcessId != entity.ProcessId ||
            dto.UomId != entity.UomId ||
            !string.Equals(dto.WIPBatchNo, entity.WIPBatchNo, StringComparison.Ordinal))
        {
            return Result<int>.Failure("WIP source lineage (BatchNo, ProductionBatch, Operation, Process, Output, UOM) is immutable.");
        }

        if (dto.WarehouseLocationId.HasValue && dto.WarehouseLocationId.Value > 0 && dto.WarehouseLocationId != entity.WarehouseLocationId)
        {
            var locOk = await (from wl in context.WarehouseLocation.AsNoTracking()
                               join w in context.Warehouse.AsNoTracking() on wl.WarehouseId equals w.Id
                               where wl.Id == dto.WarehouseLocationId.Value && !wl.IsDelete && wl.IsActive &&
                                     w.BranchId == request.BranchId && w.PlantId == request.PlantId && !w.IsDelete && w.IsActive
                               select wl.Id).AnyAsync(ct);
            if (!locOk)
                return Result<int>.Failure("Target WarehouseLocation not found or inactive in your plant scope.");
        }

        if (entity.RowVersion is { Length: > 0 } && dto.RowVersion is not { Length: > 0 })
            return Result<int>.Failure("Refresh this record before editing. RowVersion is required.");

        // Optimistic concurrency check: RowVersion is mandatory for edits (no stale-edit bypass)
        if (dto.RowVersion == null || dto.RowVersion.Length == 0)
            return Result<int>.Failure("CONFLICT: RowVersion is required to update a WIP batch. Please refresh and try again.");

        if (entity.RowVersion is { Length: > 0 } && !entity.RowVersion.SequenceEqual(dto.RowVersion))
            return Result<int>.Failure("CONFLICT: This WIP batch was modified by another user. Please refresh and try again.");

        context.SetRowVersionOriginalValue(entity, dto.RowVersion);

        entity.WarehouseLocationId = dto.WarehouseLocationId;
        entity.BarcodeId = dto.BarcodeId;
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<int>.Failure("CONFLICT: This WIP batch was modified by another user. Please refresh and try again.");
        }

        return Result<int>.Success(entity.Id, "WIPBatch metadata updated successfully.");
    }
}


