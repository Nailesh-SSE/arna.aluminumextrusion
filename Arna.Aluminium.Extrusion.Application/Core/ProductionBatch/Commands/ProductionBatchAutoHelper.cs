using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;

internal static class ProductionBatchAutoHelper
{
    public static async Task EnsureWipBatchForOperationAsync(
        IApplicationDbContext context,
        int productionOperationId,
        decimal? outputWeight,
        int userId,
        CancellationToken cancellationToken)
    {
        var opInfo = await context.ProductionOperation.AsNoTracking()
            .Where(op => op.Id == productionOperationId && !op.IsDelete)
            .Select(op => new { op.BranchId, op.PlantId, op.ProductionOrderItemId })
            .FirstOrDefaultAsync(cancellationToken);

        if (opInfo == null) return;

        var siblingOpIds = await context.ProductionOperation.AsNoTracking()
            .Where(op => op.ProductionOrderItemId == opInfo.ProductionOrderItemId && !op.IsDelete)
            .Select(op => op.Id)
            .ToListAsync(cancellationToken);

        decimal totalStretchedWeight = await context.StretchingLog.AsNoTracking()
            .Where(s => siblingOpIds.Contains(s.ProductionOperationId) && !s.IsDelete && s.EndTime != null)
            .SumAsync(s => s.OutputWeight ?? 0m, cancellationToken);

        var existingBatch = await context.ProductionBatch
            .FirstOrDefaultAsync(b => b.ProductionOrderItemId == opInfo.ProductionOrderItemId && !b.IsDelete, cancellationToken);

        if (existingBatch != null)
        {
            if (totalStretchedWeight > 0m && existingBatch.Weight != totalStretchedWeight)
            {
                existingBatch.Weight = totalStretchedWeight;
                existingBatch.UpdatedBy = userId;
                existingBatch.UpdatedOn = DateTime.UtcNow;
                await context.SaveChangesAsync(cancellationToken);
            }
            return;
        }

        var wipStatusId = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "PRODUCTION_BATCH" && s.StatusCode == "WIP" && !s.IsDelete && s.IsActive)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (!wipStatusId.HasValue) return;

        var poItem = await context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.Id == opInfo.ProductionOrderItemId && !i.IsDelete)
            .Select(i => new
            {
                i.ItemId,
                i.ProfileId,
                i.AlloyId,
                i.TemperId,
                i.PlannedQuantity,
                i.UomId,
                i.RequiredLengthMm
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (poItem == null) return;

        var maxBatchId = await context.ProductionBatch.AsNoTracking()
            .Where(b => b.BranchId == opInfo.BranchId && b.PlantId == opInfo.PlantId)
            .MaxAsync(b => (int?)b.Id, cancellationToken) ?? 0;

        var nowUtc = DateTime.UtcNow;
        var batchNo = $"B-{nowUtc:yyyyMM}-{maxBatchId + 1:D4}";

        context.ProductionBatch.Add(new Domain.Entities.Core.ProductionBatch
        {
            BranchId = opInfo.BranchId,
            PlantId = opInfo.PlantId,
            ProductionOrderItemId = opInfo.ProductionOrderItemId,
            BatchNo = batchNo,
            ProfileId = poItem.ProfileId,
            AlloyId = poItem.AlloyId,
            TargetTemperId = poItem.TemperId,
            Quantity = poItem.PlannedQuantity,
            UomId = poItem.UomId,
            Weight = totalStretchedWeight > 0m ? totalStretchedWeight : (outputWeight ?? 0m),
            StatusId = wipStatusId.Value,
            ItemId = poItem.ItemId,
            RequiredLengthMm = poItem.RequiredLengthMm,
            IsActive = true,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = nowUtc,
            UpdatedBy = userId,
            UpdatedOn = nowUtc
        });
        await context.SaveChangesAsync(cancellationToken);
    }
}
