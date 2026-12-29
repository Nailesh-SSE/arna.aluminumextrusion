using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

/// <summary>
/// Centralizes intra-step time-range checks, quality-hold/rejection exclusions,
/// and material-movement-based gating across Heating, Extrusion, Cooling, Stretching, Cutting, and Output/Rejection.
/// </summary>
internal static class ProductionExecutionDateHelper
{
    public static Result ValidateTimeRange(DateTime? startTime, DateTime? endTime, string stepLabel)
    {
        if (endTime.HasValue && !startTime.HasValue)
            return Result.Failure($"{stepLabel}: Start Time is required when End Time is specified.");

        if (startTime.HasValue && endTime.HasValue && endTime.Value < startTime.Value)
            return Result.Failure($"{stepLabel}: End Time cannot be earlier than Start Time.");

        if (startTime.HasValue && startTime.Value > DateTime.UtcNow.AddHours(14))
            return Result.Failure($"{stepLabel}: Start Time cannot be in the future.");

        return Result.Success();
    }

    public static async Task<Result> ValidateOperationNotOnHoldAsync(
        IApplicationDbContext context,
        int productionOperationId,
        CancellationToken cancellationToken)
    {
        if (productionOperationId <= 0) return Result.Success();

        var opStatus = await (from op in context.ProductionOperation.AsNoTracking()
                              join st in context.StatusMaster.AsNoTracking() on op.StatusId equals st.Id
                              where op.Id == productionOperationId && !op.IsDelete
                              select new { st.StatusCode, st.StatusName })
            .FirstOrDefaultAsync(cancellationToken);

        if (opStatus?.StatusCode is "HOLD" or "CANCELLED")
            return Result.Failure($"Operation is currently '{opStatus.StatusName}' and cannot process material.");

        return Result.Success();
    }

    public static async Task<Result> ValidateHeatingAgainstMaterialIssueAsync(
        IApplicationDbContext context,
        int materialIssueId,
        IReadOnlyCollection<BilletHeatingChargeItemCommandDto> items,
        int? excludeChargeId,
        CancellationToken cancellationToken)
    {
        var issueStatus = await (from mi in context.MaterialIssue.AsNoTracking()
                                 join st in context.StatusMaster.AsNoTracking() on mi.StatusId equals st.Id
                                 where mi.Id == materialIssueId && !mi.IsDelete
                                 select new { mi.IssueNo, st.StatusCode, st.StatusName })
            .FirstOrDefaultAsync(cancellationToken);

        if (issueStatus == null)
            return Result.Failure("Selected Material Issue was not found.");

        if (issueStatus.StatusCode is "DRAFT" or "CANCELLED")
            return Result.Failure($"Material Issue '{issueStatus.IssueNo}' is in '{issueStatus.StatusName}' status and cannot be charged to a furnace before it is issued.");

        var itemIds = items.Where(i => i.MaterialIssueItemId > 0).Select(i => i.MaterialIssueItemId).Distinct().ToList();
        if (itemIds.Count == 0) return Result.Success();

        var issuedByItem = await context.MaterialIssueItem.AsNoTracking()
            .Where(ii => itemIds.Contains(ii.Id) && !ii.IsDelete)
            .ToDictionaryAsync(ii => ii.Id, ii => ii.IssuedQuantity, cancellationToken);

        var allocatedByItem = await context.BilletHeatingChargeItem.AsNoTracking()
            .Where(hi => itemIds.Contains(hi.MaterialIssueItemId) &&
                         !hi.IsDelete &&
                         (!excludeChargeId.HasValue || hi.BilletHeatingChargeId != excludeChargeId.Value))
            .GroupBy(hi => hi.MaterialIssueItemId)
            .Select(g => new { MaterialIssueItemId = g.Key, Allocated = g.Sum(x => x.AllocatedQuantity) })
            .ToDictionaryAsync(x => x.MaterialIssueItemId, x => x.Allocated, cancellationToken);

        foreach (var item in items.Where(i => i.MaterialIssueItemId > 0))
        {
            if (!issuedByItem.TryGetValue(item.MaterialIssueItemId, out var issuedQty))
                return Result.Failure($"Material Issue Item #{item.MaterialIssueItemId} was not found.");

            decimal alreadyAllocated = allocatedByItem.TryGetValue(item.MaterialIssueItemId, out var a) ? a : 0m;
            decimal remaining = Math.Max(0m, issuedQty - alreadyAllocated);
            decimal requested = Math.Max(item.AllocatedQuantity, item.HeatedQuantity);

            if (requested > remaining)
                return Result.Failure($"Heating quantity ({requested:0.###}) exceeds remaining unallocated quantity ({remaining:0.###}) on Material Issue '{issueStatus.IssueNo}'.");
        }

        return Result.Success();
    }

    public static async Task<Result> ValidateExtrusionAgainstHeatingAsync(
        IApplicationDbContext context,
        IReadOnlyCollection<ExtrusionRunItemCommandDto> items,
        int? excludeExtrusionRunId,
        CancellationToken cancellationToken)
    {
        foreach (var item in items)
        {
            var rangeCheck = ValidateTimeRange(item.StartTime, item.EndTime, $"Extrusion Item #{item.SequenceNo}");
            if (!rangeCheck.IsSuccess) return rangeCheck;
        }

        var heatingItemIds = items
            .Where(i => i.BilletHeatingChargeItemId > 0)
            .Select(i => i.BilletHeatingChargeItemId)
            .Distinct()
            .ToList();

        if (heatingItemIds.Count == 0) return Result.Success();

        var heatingInfo = await (from hi in context.BilletHeatingChargeItem.AsNoTracking()
                                 join hc in context.BilletHeatingCharge.AsNoTracking() on hi.BilletHeatingChargeId equals hc.Id
                                 where heatingItemIds.Contains(hi.Id) && !hi.IsDelete && !hc.IsDelete
                                 select new
                                 {
                                     hi.Id,
                                     hi.HeatedQuantity,
                                     hc.ChargeNo,
                                     hc.ProductionOperationId,
                                     hc.StartTime,
                                     hc.EndTime,
                                     hc.TargetTemperature,
                                     hc.ActualTemperature,
                                     hc.TargetSoakTimeMinutes,
                                     hc.ActualSoakTimeMinutes
                                 })
            .ToListAsync(cancellationToken);

        var alreadyConsumedMap = await context.ExtrusionRunItem.AsNoTracking()
            .Where(e => heatingItemIds.Contains(e.BilletHeatingChargeItemId) &&
                        !e.IsDelete &&
                        (!excludeExtrusionRunId.HasValue || e.ExtrusionRunId != excludeExtrusionRunId.Value))
            .GroupBy(e => e.BilletHeatingChargeItemId)
            .Select(g => new { BilletHeatingChargeItemId = g.Key, Consumed = g.Sum(x => x.InputWeight ?? 0m) })
            .ToDictionaryAsync(x => x.BilletHeatingChargeItemId, x => x.Consumed, cancellationToken);

        foreach (var item in items.Where(i => i.BilletHeatingChargeItemId > 0))
        {
            var hc = heatingInfo.FirstOrDefault(h => h.Id == item.BilletHeatingChargeItemId);
            if (hc == null) continue;

            if (hc.ProductionOperationId.HasValue)
            {
                var holdCheck = await ValidateOperationNotOnHoldAsync(context, hc.ProductionOperationId.Value, cancellationToken);
                if (!holdCheck.IsSuccess) return holdCheck;
            }

            if (!hc.StartTime.HasValue)
                return Result.Failure($"Extrusion cannot start before Billet Heating Charge '{hc.ChargeNo}' has started.");

            bool thermalReady = hc.EndTime.HasValue ||
                ((!hc.TargetTemperature.HasValue || (hc.ActualTemperature.HasValue && hc.ActualTemperature.Value >= hc.TargetTemperature.Value - 15m)) &&
                 (!hc.TargetSoakTimeMinutes.HasValue || (hc.ActualSoakTimeMinutes.HasValue && hc.ActualSoakTimeMinutes.Value >= hc.TargetSoakTimeMinutes.Value)));

            if (!thermalReady)
                return Result.Failure($"Billet in Heating Charge '{hc.ChargeNo}' has not yet reached target heating/soaking condition or completed heating.");

            decimal alreadyConsumed = alreadyConsumedMap.TryGetValue(hc.Id, out var c) ? c : 0m;
            decimal remaining = hc.HeatedQuantity - alreadyConsumed;
            if (remaining <= 0m)
                return Result.Failure($"No unconsumed heated billet quantity remains in Heating Charge '{hc.ChargeNo}' for Extrusion Item #{item.SequenceNo}.");

            if (item.InputWeight.HasValue && item.InputWeight.Value > remaining)
                return Result.Failure($"Extrusion Item #{item.SequenceNo} Input Weight ({item.InputWeight.Value:0.###}) exceeds available heated quantity ({remaining:0.###}) in Heating Charge '{hc.ChargeNo}'.");

            if (item.StartTime.HasValue && item.StartTime.Value < hc.StartTime.Value)
                return Result.Failure($"Extrusion Item #{item.SequenceNo} Start Time ({item.StartTime.Value:dd-MMM-yyyy HH:mm}) cannot be earlier than Billet Heating '{hc.ChargeNo}' Start Time ({hc.StartTime.Value:dd-MMM-yyyy HH:mm}).");
        }

        return Result.Success();
    }

    public static async Task<Result> ValidateCoolingAgainstExtrusionAsync(
        IApplicationDbContext context,
        int extrusionRunId,
        int? extrusionRunItemId,
        DateTime? coolingStartTime,
        DateTime? coolingEndTime,
        decimal? cooledWeight,
        int? excludeCoolingLogId,
        CancellationToken cancellationToken)
    {
        var rangeCheck = ValidateTimeRange(coolingStartTime, coolingEndTime, "Cooling Log");
        if (!rangeCheck.IsSuccess) return rangeCheck;

        var run = await context.ExtrusionRun.AsNoTracking()
            .Where(r => r.Id == extrusionRunId && !r.IsDelete)
            .Select(r => new { r.Id, r.RunNo, r.ProductionOperationId })
            .FirstOrDefaultAsync(cancellationToken);
        if (run == null)
            return Result.Failure("Selected Extrusion Run was not found.");

        var holdCheck = await ValidateOperationNotOnHoldAsync(context, run.ProductionOperationId, cancellationToken);
        if (!holdCheck.IsSuccess) return holdCheck;

        var itemQuery = context.ExtrusionRunItem.AsNoTracking()
            .Where(i => i.ExtrusionRunId == extrusionRunId && !i.IsDelete);
        if (extrusionRunItemId is > 0)
            itemQuery = itemQuery.Where(i => i.Id == extrusionRunItemId.Value);

        var runItems = await itemQuery
            .Select(i => new { i.StartTime, i.OutputWeight })
            .ToListAsync(cancellationToken);

        decimal totalExtrudedOutput = runItems.Sum(i => i.OutputWeight ?? 0m);
        if (totalExtrudedOutput <= 0m)
            return Result.Failure($"Cooling cannot start until Extrusion Run '{run.RunNo}' has positive extruded output weight (> 0) released from the press.");

        decimal rejectedExtrusionWeight = await context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionOperationId == run.ProductionOperationId && !r.IsDelete)
            .SumAsync(r => r.RejectedWeight, cancellationToken);

        decimal eligibleExtruded = Math.Max(0m, totalExtrudedOutput - rejectedExtrusionWeight);
        if (eligibleExtruded <= 0m)
            return Result.Failure($"No eligible extruded material remains for cooling on Extrusion Run '{run.RunNo}' after rejections/holds.");

        if (cooledWeight.HasValue && cooledWeight.Value > 0m)
        {
            decimal alreadyCooled = await context.CoolingLog.AsNoTracking()
                .Where(c => c.ExtrusionRunId == extrusionRunId &&
                            (!extrusionRunItemId.HasValue || c.ExtrusionRunItemId == extrusionRunItemId) &&
                            !c.IsDelete &&
                            (!excludeCoolingLogId.HasValue || c.Id != excludeCoolingLogId.Value))
                .SumAsync(c => c.CooledWeight ?? 0m, cancellationToken);

            decimal remainingToCool = eligibleExtruded - alreadyCooled;
            if (cooledWeight.Value > remainingToCool)
                return Result.Failure($"Cooled Weight ({cooledWeight.Value:0.###}) exceeds remaining eligible extruded output ({remainingToCool:0.###}) for Extrusion Run '{run.RunNo}'.");
        }

        var itemStarts = runItems.Where(i => i.StartTime.HasValue).Select(i => i.StartTime!.Value).ToList();
        if (coolingStartTime.HasValue && itemStarts.Count > 0 && coolingStartTime.Value < itemStarts.Min())
            return Result.Failure($"Cooling Start Time ({coolingStartTime.Value:dd-MMM-yyyy HH:mm}) cannot be earlier than Extrusion Run '{run.RunNo}' Start Time ({itemStarts.Min():dd-MMM-yyyy HH:mm}).");

        return Result.Success();
    }

    public static async Task<Result> ValidateStretchingAgainstCoolingAsync(
        IApplicationDbContext context,
        int extrusionRunId,
        DateTime? stretchingStartTime,
        DateTime? stretchingEndTime,
        decimal? stretchingInputWeight,
        int? excludeStretchingLogId,
        CancellationToken cancellationToken)
    {
        var rangeCheck = ValidateTimeRange(stretchingStartTime, stretchingEndTime, "Stretching Log");
        if (!rangeCheck.IsSuccess) return rangeCheck;

        var coolingLogs = await context.CoolingLog.AsNoTracking()
            .Where(c => c.ExtrusionRunId == extrusionRunId && !c.IsDelete)
            .Select(c => new { c.ProductionOperationId, c.StartTime, c.EndTime, c.CooledWeight })
            .ToListAsync(cancellationToken);

        foreach (var opId in coolingLogs.Select(c => c.ProductionOperationId).Distinct())
        {
            var holdCheck = await ValidateOperationNotOnHoldAsync(context, opId, cancellationToken);
            if (!holdCheck.IsSuccess) return holdCheck;
        }

        // Support sub-batch/lot cooling: either a cooling record is completed (EndTime != null) OR explicit CooledWeight > 0 is released
        var readyCooling = coolingLogs.Where(c => c.EndTime.HasValue || (c.CooledWeight ?? 0m) > 0m).ToList();
        if (readyCooling.Count == 0)
            return Result.Failure("Stretching cannot start until cooled material is available (a completed Cooling Log or released Cooled Weight > 0 is required).");

        decimal totalExtruded = await context.ExtrusionRunItem.AsNoTracking()
            .Where(i => i.ExtrusionRunId == extrusionRunId && !i.IsDelete)
            .SumAsync(i => i.OutputWeight ?? 0m, cancellationToken);

        decimal explicitCooled = readyCooling.Sum(c => c.CooledWeight ?? 0m);
        decimal availableCooledPool = explicitCooled > 0m ? explicitCooled : totalExtruded;

        var coolingOpIds = coolingLogs.Select(c => c.ProductionOperationId).Distinct().ToList();
        decimal rejectedCoolingWeight = coolingOpIds.Count > 0
            ? await context.ProductionRejection.AsNoTracking()
                .Where(r => coolingOpIds.Contains(r.ProductionOperationId) && !r.IsDelete)
                .SumAsync(r => r.RejectedWeight, cancellationToken)
            : 0m;

        decimal eligibleCooledPool = Math.Max(0m, availableCooledPool - rejectedCoolingWeight);

        if (stretchingInputWeight.HasValue && stretchingInputWeight.Value > 0m && eligibleCooledPool > 0m)
        {
            decimal alreadyStretched = await context.StretchingLog.AsNoTracking()
                .Where(s => s.ExtrusionRunId == extrusionRunId &&
                            !s.IsDelete &&
                            (!excludeStretchingLogId.HasValue || s.Id != excludeStretchingLogId.Value))
                .SumAsync(s => s.InputWeight ?? 0m, cancellationToken);

            decimal remainingCooled = eligibleCooledPool - alreadyStretched;
            if (stretchingInputWeight.Value > remainingCooled)
                return Result.Failure($"Stretching Input Weight ({stretchingInputWeight.Value:0.###}) exceeds available cooled material ({remainingCooled:0.###}) after rejections/holds.");
        }

        if (stretchingStartTime.HasValue)
        {
            var coolingStarts = readyCooling.Where(c => c.StartTime.HasValue).Select(c => c.StartTime!.Value).ToList();
            if (coolingStarts.Count > 0 && stretchingStartTime.Value < coolingStarts.Min())
                return Result.Failure($"Stretching Start Time ({stretchingStartTime.Value:dd-MMM-yyyy HH:mm}) cannot be earlier than Cooling Start Time ({coolingStarts.Min():dd-MMM-yyyy HH:mm}).");
        }

        return Result.Success();
    }

    public static async Task<Result> ValidateCuttingAgainstBatchesAsync(
        IApplicationDbContext context,
        IReadOnlyCollection<CuttingLogItemCommandDto> items,
        DateTime? cuttingStartTime,
        DateTime? cuttingEndTime,
        int? excludeCuttingLogId,
        CancellationToken cancellationToken)
    {
        var rangeCheck = ValidateTimeRange(cuttingStartTime, cuttingEndTime, "Cutting Log");
        if (!rangeCheck.IsSuccess) return rangeCheck;

        var batchIds = items.Where(i => i.ProductionBatchId > 0).Select(i => i.ProductionBatchId).Distinct().ToList();
        if (batchIds.Count == 0) return Result.Success();

        var batches = await context.ProductionBatch.AsNoTracking()
            .Where(b => batchIds.Contains(b.Id) && !b.IsDelete)
            .Select(b => new { b.Id, b.BatchNo, b.Weight, b.Quantity, b.ProductionOrderItemId })
            .ToListAsync(cancellationToken);

        var consumedByBatch = await context.CuttingLogItem.AsNoTracking()
            .Where(ci => batchIds.Contains(ci.ProductionBatchId) &&
                         !ci.IsDelete &&
                         (!excludeCuttingLogId.HasValue || ci.CuttingLogId != excludeCuttingLogId.Value))
            .GroupBy(ci => ci.ProductionBatchId)
            .Select(g => new { BatchId = g.Key, ConsumedWeight = g.Sum(x => x.InputWeight ?? 0m) })
            .ToDictionaryAsync(x => x.BatchId, x => x.ConsumedWeight, cancellationToken);

        var rejectedByBatch = await context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionBatchId.HasValue && batchIds.Contains(r.ProductionBatchId.Value) && !r.IsDelete)
            .GroupBy(r => r.ProductionBatchId!.Value)
            .Select(g => new { BatchId = g.Key, RejectedWeight = g.Sum(x => x.RejectedWeight) })
            .ToDictionaryAsync(x => x.BatchId, x => x.RejectedWeight, cancellationToken);

        foreach (var item in items.Where(i => i.ProductionBatchId > 0))
        {
            var batch = batches.FirstOrDefault(b => b.Id == item.ProductionBatchId);
            if (batch == null) continue;

            if (batch.Weight <= 0m && batch.Quantity <= 0m)
                return Result.Failure($"Production Batch '{batch.BatchNo}' has no eligible stretched material available for cutting.");

            if (item.InputWeight.HasValue && item.InputWeight.Value > 0m && batch.Weight > 0m)
            {
                decimal consumed = consumedByBatch.TryGetValue(batch.Id, out var c) ? c : 0m;
                decimal rejected = rejectedByBatch.TryGetValue(batch.Id, out var r) ? r : 0m;
                decimal remaining = Math.Max(0m, batch.Weight - consumed - rejected);
                if (item.InputWeight.Value > remaining)
                    return Result.Failure($"Cutting Input Weight ({item.InputWeight.Value:0.###}) exceeds available eligible weight ({remaining:0.###}) in Production Batch '{batch.BatchNo}'.");
            }
        }

        return Result.Success();
    }

    public static async Task<Result> ValidateOutputOrRejectionAgainstCuttingAsync(
        IApplicationDbContext context,
        int productionOperationId,
        int? productionBatchId,
        decimal requestedQuantity,
        DateTime eventDateTime,
        int? excludeOutputId,
        int? excludeRejectionId,
        string label,
        CancellationToken cancellationToken)
    {
        if (eventDateTime > DateTime.UtcNow.AddHours(14))
            return Result.Failure($"{label} Date/Time cannot be in the future.");

        var holdCheck = await ValidateOperationNotOnHoldAsync(context, productionOperationId, cancellationToken);
        if (!holdCheck.IsSuccess) return holdCheck;

        if (!productionBatchId.HasValue || productionBatchId.Value <= 0)
            return Result.Success();

        var cuttingItems = await (from ci in context.CuttingLogItem.AsNoTracking()
                                  join cl in context.CuttingLog.AsNoTracking() on ci.CuttingLogId equals cl.Id
                                  where ci.ProductionBatchId == productionBatchId.Value && !ci.IsDelete && !cl.IsDelete
                                  select new { ci.NoOfPieces, ci.OutputWeight, cl.StartTime })
            .ToListAsync(cancellationToken);

        decimal totalCutPieces = cuttingItems.Sum(c => (decimal)c.NoOfPieces);
        decimal totalCutWeight = cuttingItems.Sum(c => c.OutputWeight ?? 0m);
        if (totalCutPieces <= 0m && totalCutWeight <= 0m)
            return Result.Failure($"{label} cannot be recorded before cut material is available from Cutting Log for the selected batch.");

        var cuttingStarts = cuttingItems.Where(c => c.StartTime.HasValue).Select(c => c.StartTime!.Value).ToList();
        if (cuttingStarts.Count > 0 && eventDateTime < cuttingStarts.Min())
            return Result.Failure($"{label} Date/Time ({eventDateTime:dd-MMM-yyyy HH:mm}) cannot be earlier than Cutting Start Time ({cuttingStarts.Min():dd-MMM-yyyy HH:mm}).");

        if (totalCutPieces > 0m && requestedQuantity > 0m)
        {
            var pendingOutputStatusIds = await context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "PRODUCTION_OUTPUT" && s.StatusCode == "PENDING" && !s.IsDelete)
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            decimal alreadyOutput = await context.ProductionOutput.AsNoTracking()
                .Where(o => o.ProductionBatchId == productionBatchId.Value &&
                            !o.IsDelete &&
                            !pendingOutputStatusIds.Contains(o.StatusId) &&
                            (!excludeOutputId.HasValue || o.Id != excludeOutputId.Value))
                .SumAsync(o => o.Quantity, cancellationToken);

            decimal alreadyRejected = await context.ProductionRejection.AsNoTracking()
                .Where(r => r.ProductionBatchId == productionBatchId.Value &&
                            !r.IsDelete &&
                            (!excludeRejectionId.HasValue || r.Id != excludeRejectionId.Value))
                .SumAsync(r => r.RejectedQuantity, cancellationToken);

            decimal remainingCutQty = totalCutPieces - alreadyOutput - alreadyRejected;
            if (requestedQuantity > remainingCutQty)
                return Result.Failure($"{label} Quantity ({requestedQuantity:0.###}) exceeds remaining eligible cut quantity ({Math.Max(0m, remainingCutQty):0.###}) for this batch.");
        }

        return Result.Success();
    }
}
