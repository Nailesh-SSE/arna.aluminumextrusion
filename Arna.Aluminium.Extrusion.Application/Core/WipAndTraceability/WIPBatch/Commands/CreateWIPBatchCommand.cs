using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;

public record CreateWIPBatchCommand(WIPBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateWIPBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateWIPBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWIPBatchCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var dto = request.Dto;
        var batchOk = await context.ProductionBatch.AsNoTracking()
            .AnyAsync(b => b.Id == dto.ProductionBatchId && b.BranchId == request.BranchId && b.PlantId == request.PlantId && !b.IsDelete && b.IsActive, ct);
        if (!batchOk)
            return Result<int>.Failure("ProductionBatch not found or inactive in your plant scope.");

        var opOk = await context.ProductionOperation.AsNoTracking()
            .AnyAsync(o => o.Id == dto.ProductionOperationId && o.BranchId == request.BranchId && o.PlantId == request.PlantId && !o.IsDelete && o.IsActive, ct);
        if (!opOk)
            return Result<int>.Failure("ProductionOperation not found or inactive in your plant scope.");

        var processOk = await context.ProcessMaster.AsNoTracking()
            .AnyAsync(p => p.Id == dto.ProcessId && p.BranchId == request.BranchId && !p.IsDelete && p.IsActive, ct);
        if (!processOk)
            return Result<int>.Failure("ProcessMaster not found or inactive in your branch scope.");

        var uomOk = await context.Uom.AsNoTracking()
            .AnyAsync(u => u.Id == dto.UomId && u.BranchId == request.BranchId && !u.IsDelete && u.IsActive, ct);
        if (!uomOk)
            return Result<int>.Failure("UOM not found or inactive in your branch scope.");

        if (dto.WarehouseLocationId.HasValue && dto.WarehouseLocationId.Value > 0)
        {
            var locOk = await (from wl in context.WarehouseLocation.AsNoTracking()
                               join w in context.Warehouse.AsNoTracking() on wl.WarehouseId equals w.Id
                               where wl.Id == dto.WarehouseLocationId.Value && !wl.IsDelete && wl.IsActive &&
                                     w.BranchId == request.BranchId && w.PlantId == request.PlantId && !w.IsDelete && w.IsActive
                               select wl.Id).AnyAsync(ct);
            if (!locOk)
                return Result<int>.Failure("WarehouseLocation not found or inactive in your plant scope.");
        }

        if (dto.ProductionOutputId.HasValue && dto.ProductionOutputId.Value > 0)
        {
            var outOk = await context.ProductionOutput.AsNoTracking()
                .AnyAsync(o => o.Id == dto.ProductionOutputId.Value && o.BranchId == request.BranchId && o.PlantId == request.PlantId && !o.IsDelete, ct);
            if (!outOk)
                return Result<int>.Failure("ProductionOutput not found in your plant scope.");
        }

        var entity = new Domain.Entities.Core.WIPBatch
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ProductionBatchId = dto.ProductionBatchId,
            ProcessId = dto.ProcessId,
            WarehouseLocationId = dto.WarehouseLocationId,
            Quantity = dto.Quantity,
            UomId = dto.UomId,
            Weight = dto.Weight,
            BarcodeId = dto.BarcodeId,
            StatusId = dto.StatusId,
            WIPBatchNo = dto.WIPBatchNo,
            ProductionOutputId = dto.ProductionOutputId,
            ProductionOperationId = dto.ProductionOperationId,
            ReceivedDateTime = dto.ReceivedDateTime,
            ClosedDateTime = dto.ClosedDateTime,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.WIPBatch.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPBatch created successfully.");
    }
}
