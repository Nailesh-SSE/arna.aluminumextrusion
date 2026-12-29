using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public record StageAutoResult(bool Created, string Message, int? GeneratedId = null, string? AssignedWorkerName = null);

/// <summary>
/// Auto-generates pending/draft records for the next shop-floor stage when a prior stage completes,
/// supporting both Mode A (Shared Pool unclaimed tasks) and Mode B (Per-Worker Quota Split),
/// and auto-generating Pending Production Output queue rows after Cutting completes.
/// </summary>
public static class StageAutoGenerationHelper
{
    private sealed record WorkerAssignment(int UserId, decimal? AllocatedQuantity, bool IsQuotaSplit);

    private static Task<bool> HasAssignedJobCardAsync(
        IApplicationDbContext context, Domain.Entities.Core.ProductionOrder order, CancellationToken cancellationToken)
    {
        var workingStatuses = context.StatusMaster.AsNoTracking()
            .Where(status => status.BranchId == order.BranchId && status.StatusGroup == "JOB_CARD")
            .Where(status => status.IsActive && !status.IsDelete)
            .Where(status => status.StatusCode == "ASSIGNED" || status.StatusCode == "IN_PROGRESS")
            .Select(status => status.Id);

        return context.JobCard.AsNoTracking()
            .Where(card => card.BranchId == order.BranchId && card.PlantId == order.PlantId)
            .Where(card => card.ProductionOrderId == order.Id && card.IsActive && !card.IsDelete)
            .AnyAsync(card => workingStatuses.Contains(card.StatusId), cancellationToken);
    }

    private static async Task<List<IssuedMaterialQuery.IssuedLine>> GetHeatingMaterialsAsync(
        IApplicationDbContext context, Domain.Entities.Core.ProductionOrder order,
        int? heatingOrderLineId, CancellationToken cancellationToken)
    {
        var orderLineIds = await context.ProductionOrderItem.AsNoTracking()
            .Where(line => line.ProductionOrderId == order.Id && line.IsActive && !line.IsDelete)
            .Select(line => line.Id)
            .ToListAsync(cancellationToken);

        var material = new IssuedMaterialQuery(context, order.BranchId, order.PlantId, order.Id);
        var available = await material.GetAvailableLinesAsync(orderLineIds,
            subtractHeatingAllocations: true, allowLegacyIssueWithoutRequest: true, cancellationToken);

        return available.Where(line => line.Item.RawMaterialLotId.HasValue)
            .Where(line => line.ProductionOrderItemId == heatingOrderLineId ||
                (heatingOrderLineId == null && orderLineIds.Count == 1))
            .ToList();
    }
    public static async Task<StageAutoResult> TryGeneratePendingHeatingChargeAsync(
        IApplicationDbContext context,
        int productionOrderId,
        int actorUserId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        if (productionOrderId <= 0)
            return new StageAutoResult(false, "Production Order is not specified.");

        var productionOrder = await context.ProductionOrder.AsNoTracking()
            .FirstOrDefaultAsync(order => order.Id == productionOrderId && !order.IsDelete, cancellationToken);
        if (productionOrder == null || !productionOrder.IsActive)
            return new StageAutoResult(false, "Active Production Order not found.");

        if (!await HasAssignedJobCardAsync(context, productionOrder, cancellationToken))
            return new StageAutoResult(false, "Waiting for job card assignment.");
        var draftStatusId = await ResolveStatusIdAsync(context, productionOrder.BranchId, "BILLET_HEATING", new[] { "DRAFT", "HEATING" }, cancellationToken);
        if (!draftStatusId.HasValue)
            return new StageAutoResult(false, "Billet Heating DRAFT status is not configured.");

        var heatingOperation = await ResolveStageOperationAsync(context, productionOrder.Id, "HEAT", "Heat", null, cancellationToken);
        int? machineId = heatingOperation?.MachineId ?? await ResolveDefaultMachineIdAsync(context, productionOrder.BranchId, productionOrder.PlantId, cancellationToken);
        if (!machineId.HasValue)
            return new StageAutoResult(false, "No active machine found to assign Billet Heating Charge.");

        var assignments = await ResolveStageWorkerAssignmentsAsync(context, productionOrder.Id, heatingOperation?.Id, actorUserId, cancellationToken);
        bool isQuotaMode = assignments.Any(a => a.IsQuotaSplit);

        if (!isQuotaMode)
        {
            var openStatuses = context.StatusMaster.AsNoTracking()
                .Where(status => status.StatusGroup == "BILLET_HEATING" && status.BranchId == productionOrder.BranchId)
                .Where(status => status.StatusCode == "DRAFT" || status.StatusCode == "HEATING");

            var openCharge = await context.BilletHeatingCharge.AsNoTracking()
                .Where(charge => charge.ProductionOrderId == productionOrderId && !charge.IsDelete)
                .Join(openStatuses, charge => charge.StatusId, status => status.Id,
                    (charge, status) => new { charge.Id, charge.ChargeNo, status.StatusName })
                .OrderBy(charge => charge.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (openCharge != null)
                return new StageAutoResult(false,
                    $"Order {productionOrder.ProductionOrderNo} is already under progress at Billet Heating ({openCharge.ChargeNo} - {openCharge.StatusName}).",
                    openCharge.Id);
        }
        var available = await GetHeatingMaterialsAsync(context, productionOrder, heatingOperation?.ProductionOrderItemId, cancellationToken);
        var lotIds = available.Select(line => line.Item.RawMaterialLotId!.Value).Distinct().ToArray();
        var lots = await context.RawMaterialLot.AsNoTracking()
            .Where(lot => lot.BranchId == productionOrder.BranchId && lot.PlantId == productionOrder.PlantId && !lot.IsDelete)
            .Where(lot => lotIds.Contains(lot.Id))
            .ToDictionaryAsync(lot => lot.Id, cancellationToken);

        var eligible = available.Where(line =>
            lots.TryGetValue(line.Item.RawMaterialLotId!.Value, out var lot) && lot.ItemId == line.Item.ItemId).ToList();
        if (eligible.Count == 0)
            return new StageAutoResult(false, $"No unallocated issued billets remain for order {productionOrder.ProductionOrderNo}.");

        // One charge header can identify only one issue and unit.
        var firstItem = eligible[0].Item;
        var issueNumber = eligible[0].IssueNumber;
        var remainingPool = eligible.Where(line => line.Item.MaterialIssueId == firstItem.MaterialIssueId &&
            line.Item.UomId == firstItem.UomId).ToList();
        var now = DateTime.UtcNow;

        if (!isQuotaMode)
        {
            int operatorUserId = assignments[0].UserId;
            string chargeNo = docNoGenerator != null
                ? await docNoGenerator.NextAsync(productionOrder.BranchId, productionOrder.PlantId, "BHC", now.ToString("yyyyMMdd"), 4, cancellationToken)
                : $"BHC-{now:yyyyMMdd}-{await _CountHeatingAsync(context, productionOrder.BranchId, productionOrder.PlantId, cancellationToken) + 1:D4}";
            var charge = new Domain.Entities.Core.BilletHeatingCharge
            {
                BranchId = productionOrder.BranchId,
                PlantId = productionOrder.PlantId,
                ChargeNo = chargeNo,
                ProductionOrderId = productionOrder.Id,
                ProductionOperationId = heatingOperation?.Id,
                MaterialIssueId = remainingPool[0].Item.MaterialIssueId,
                FurnaceMachineId = machineId.Value,
                OperatorUserId = operatorUserId,
                ClaimedByUserId = null, // Unclaimed in Mode A so any assigned worker can claim
                ClaimedAtUtc = null,
                ChargeWeight = remainingPool.Sum(x => x.Remaining),
                ChargeWeightUomId = remainingPool[0].Item.UomId,
                StatusId = draftStatusId.Value,
                Remarks = $"Auto-generated from {issueNumber}",
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };

            context.BilletHeatingCharge.Add(charge);
            await context.SaveChangesAsync(cancellationToken);

            foreach (var allocation in remainingPool)
            {
                lots.TryGetValue(allocation.Item.RawMaterialLotId!.Value, out var lot);
                context.BilletHeatingChargeItem.Add(new BilletHeatingChargeItem
                {
                    BilletHeatingChargeId = charge.Id,
                    MaterialIssueItemId = allocation.Item.Id,
                    RawMaterialLotId = allocation.Item.RawMaterialLotId!.Value,
                    AllocatedQuantity = allocation.Remaining,
                    AllocatedUomId = allocation.Item.UomId,
                    HeatedQuantity = allocation.Remaining,
                    HeatedUomId = allocation.Item.UomId,
                    NoOfBillets = 1,
                    BilletDiameter = lot?.DiameterMm,
                    BilletLength = lot?.CutLengthMm,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }
            await context.SaveChangesAsync(cancellationToken);

            var workerName = await context.Users.AsNoTracking()
                .Where(u => u.Id == operatorUserId)
                .Select(u => (u.FirstName + " " + (u.LastName ?? "")).Trim())
                .FirstOrDefaultAsync(cancellationToken);

            return new StageAutoResult(true, $"Pending Billet Heating '{charge.ChargeNo}' auto-generated for {workerName ?? "assigned operator"}.", charge.Id, workerName);
        }

        // Mode B: Explicit Per-Worker Quota Split
        var existingByWorker = await context.BilletHeatingCharge.AsNoTracking()
            .Where(h => h.ProductionOrderId == productionOrder.Id && !h.IsDelete && (heatingOperation == null || h.ProductionOperationId == heatingOperation.Id))
            .GroupBy(h => h.OperatorUserId)
            .Select(g => new { g.Key, Total = g.Sum(x => x.ChargeWeight) })
            .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var poolBalances = remainingPool.Select(x => new { x.Item, Remaining = x.Remaining }).ToList();
        var remainingByItemId = poolBalances.ToDictionary(x => x.Item.Id, x => x.Remaining);
        int sequenceOffset = 0;
        Domain.Entities.Core.BilletHeatingCharge? firstCreated = null;

        foreach (var worker in assignments)
        {
            decimal quotaRemaining = Math.Max(0m, (worker.AllocatedQuantity ?? 0m) - existingByWorker.GetValueOrDefault(worker.UserId, 0m));
            if (quotaRemaining <= 0m) continue;

            decimal totalAvailable = remainingByItemId.Values.Sum();
            decimal takeTarget = Math.Min(quotaRemaining, totalAvailable);
            if (takeTarget <= 0m) continue;

            var slices = new List<(MaterialIssueItem Item, decimal Qty)>();
            decimal leftToTake = takeTarget;
            foreach (var poolLine in poolBalances)
            {
                if (leftToTake <= 0m) break;
                decimal availableQuantity = remainingByItemId[poolLine.Item.Id];
                if (availableQuantity <= 0m) continue;
                decimal take = Math.Min(leftToTake, availableQuantity);
                remainingByItemId[poolLine.Item.Id] = availableQuantity - take;
                leftToTake -= take;
                slices.Add((poolLine.Item, take));
            }
            if (slices.Count == 0) continue;

            sequenceOffset++;
            string chargeNo = docNoGenerator != null
                ? await docNoGenerator.NextAsync(productionOrder.BranchId, productionOrder.PlantId, "BHC", now.ToString("yyyyMMdd"), 4, cancellationToken)
                : $"BHC-{now:yyyyMMdd}-{await _CountHeatingAsync(context, productionOrder.BranchId, productionOrder.PlantId, cancellationToken) + sequenceOffset:D4}";
            var charge = new Domain.Entities.Core.BilletHeatingCharge
            {
                BranchId = productionOrder.BranchId,
                PlantId = productionOrder.PlantId,
                ChargeNo = chargeNo,
                ProductionOrderId = productionOrder.Id,
                ProductionOperationId = heatingOperation?.Id,
                MaterialIssueId = slices[0].Item.MaterialIssueId,
                FurnaceMachineId = machineId.Value,
                OperatorUserId = worker.UserId,
                ClaimedByUserId = worker.UserId,
                ClaimedAtUtc = now,
                ChargeWeight = slices.Sum(s => s.Qty),
                ChargeWeightUomId = slices[0].Item.UomId,
                StatusId = draftStatusId.Value,
                Remarks = $"Auto-generated quota split from {issueNumber}",
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };
            context.BilletHeatingCharge.Add(charge);
            await context.SaveChangesAsync(cancellationToken);
            firstCreated ??= charge;

            foreach (var slice in slices)
            {
                lots.TryGetValue(slice.Item.RawMaterialLotId!.Value, out var lot);
                context.BilletHeatingChargeItem.Add(new BilletHeatingChargeItem
                {
                    BilletHeatingChargeId = charge.Id,
                    MaterialIssueItemId = slice.Item.Id,
                    RawMaterialLotId = slice.Item.RawMaterialLotId!.Value,
                    AllocatedQuantity = slice.Qty,
                    AllocatedUomId = slice.Item.UomId,
                    HeatedQuantity = slice.Qty,
                    HeatedUomId = slice.Item.UomId,
                    NoOfBillets = 1,
                    BilletDiameter = lot?.DiameterMm,
                    BilletLength = lot?.CutLengthMm,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }
            await context.SaveChangesAsync(cancellationToken);
        }

        if (firstCreated == null)
            return new StageAutoResult(false, $"Pending Billet Heating quota tasks already exist for Order {productionOrder.ProductionOrderNo}.");

        return new StageAutoResult(true, $"Pending Billet Heating quota tasks ({sequenceOffset}) auto-generated for assigned workers.", firstCreated.Id);
    }

    private static Task<int> _CountHeatingAsync(IApplicationDbContext context, int branchId, int plantId, CancellationToken ct)
        => context.BilletHeatingCharge.AsNoTracking().CountAsync(c => c.BranchId == branchId && c.PlantId == plantId, ct);

    private static Task<int> _CountRunsAsync(IApplicationDbContext context, int branchId, int plantId, CancellationToken ct)
        => context.ExtrusionRun.AsNoTracking().CountAsync(r => r.BranchId == branchId && r.PlantId == plantId, ct);

    public static async Task TryGeneratePendingExtrusionRunAsync(
        IApplicationDbContext context,
        int productionOrderId,
        int actorUserId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        if (productionOrderId <= 0) return;

        var po = await context.ProductionOrder.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productionOrderId && !p.IsDelete && p.IsActive, cancellationToken);
        if (po == null) return;

        var extrusionOp = await ResolveStageOperationAsync(context, po.Id, "EXTRU", "Extru", null, cancellationToken);
        if (extrusionOp == null) return;

        var assignments = await ResolveStageWorkerAssignmentsAsync(context, po.Id, extrusionOp.Id, actorUserId, cancellationToken);
        bool isQuotaMode = assignments.Any(a => a.IsQuotaSplit);

        if (!isQuotaMode)
        {
            bool hasOpenRun = await context.ExtrusionRun.AsNoTracking()
                .Join(context.StatusMaster.AsNoTracking(), r => r.StatusId, s => s.Id, (r, s) => new { r, s.StatusCode })
                .AnyAsync(x => x.r.ProductionOperationId == extrusionOp.Id && !x.r.IsDelete && (x.StatusCode == "DRAFT" || x.StatusCode == "RUNNING"), cancellationToken);
            if (hasOpenRun) return;
        }

        var readyCharges = await context.BilletHeatingCharge.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), c => c.StatusId, s => s.Id, (c, s) => new { c, s.StatusCode })
            .Where(x => x.c.ProductionOrderId == po.Id && !x.c.IsDelete && x.c.IsActive && (x.StatusCode == "SOAKED" || x.StatusCode == "COMPLETED"))
            .Select(x => x.c.Id)
            .ToListAsync(cancellationToken);
        if (readyCharges.Count == 0) return;

        var heatingItems = await context.BilletHeatingChargeItem.AsNoTracking()
            .Where(hi => readyCharges.Contains(hi.BilletHeatingChargeId) && !hi.IsDelete)
            .ToListAsync(cancellationToken);

        var hiIds = heatingItems.Select(hi => hi.Id).ToList();
        var extrudedByHi = hiIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await context.ExtrusionRunItem.AsNoTracking()
                .Where(ei => hiIds.Contains(ei.BilletHeatingChargeItemId) && !ei.IsDelete)
                .GroupBy(ei => ei.BilletHeatingChargeItemId)
                .Select(g => new { g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
                .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var remainingHi = heatingItems
            .Select(hi => new { Item = hi, Remaining = Math.Max(0m, hi.HeatedQuantity - extrudedByHi.GetValueOrDefault(hi.Id, 0m)) })
            .Where(x => x.Remaining > 0m)
            .ToList();
        if (remainingHi.Count == 0) return;

        var draftStatusId = await ResolveStatusIdAsync(context, po.BranchId, "EXTRUSION_RUN", new[] { "DRAFT", "RUNNING" }, cancellationToken);
        if (!draftStatusId.HasValue) return;

        int? machineId = extrusionOp.MachineId ?? await ResolveDefaultMachineIdAsync(context, po.BranchId, po.PlantId, cancellationToken);
        var poi = await context.ProductionOrderItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == extrusionOp.ProductionOrderItemId && !i.IsDelete, cancellationToken);
        int? dieId = poi?.DieId ?? await context.DieMaster.AsNoTracking()
            .Where(d => d.BranchId == po.BranchId && d.PlantId == po.PlantId && !d.IsDelete && d.IsActive)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (!machineId.HasValue || !dieId.HasValue) return;

        var now = DateTime.UtcNow;

        if (!isQuotaMode)
        {
            int operatorUserId = assignments[0].UserId;
            string runNo = docNoGenerator != null
                ? await docNoGenerator.NextAsync(po.BranchId, po.PlantId, "RUN", now.ToString("yyyyMMdd"), 4, cancellationToken)
                : $"RUN-{now:yyyyMMdd}-{await _CountRunsAsync(context, po.BranchId, po.PlantId, cancellationToken) + 1:D4}";
            var run = new Domain.Entities.Core.ExtrusionRun
            {
                BranchId = po.BranchId,
                PlantId = po.PlantId,
                RunNo = runNo,
                PressMachineId = machineId.Value,
                DieId = dieId.Value,
                OperatorUserId = operatorUserId,
                ClaimedByUserId = null,
                ClaimedAtUtc = null,
                StatusId = draftStatusId.Value,
                ProductionOperationId = extrusionOp.Id,
                PressBilletDiameter = remainingHi[0].Item.BilletDiameter,
                BilletLengthMm = remainingHi[0].Item.BilletLength,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };

            context.ExtrusionRun.Add(run);
            await context.SaveChangesAsync(cancellationToken);

            int seq = 1;
            foreach (var rem in remainingHi)
            {
                context.ExtrusionRunItem.Add(new ExtrusionRunItem
                {
                    ExtrusionRunId = run.Id,
                    BilletHeatingChargeItemId = rem.Item.Id,
                    SequenceNo = seq++,
                    InputWeight = rem.Remaining,
                    StatusId = draftStatusId.Value,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        // Mode B: Quota Split per Worker
        var existingWorkerRunTotals = await (from r in context.ExtrusionRun.AsNoTracking()
                                             join ri in context.ExtrusionRunItem.AsNoTracking() on r.Id equals ri.ExtrusionRunId
                                             where r.ProductionOperationId == extrusionOp.Id && !r.IsDelete && !ri.IsDelete && r.OperatorUserId.HasValue
                                             group ri by r.OperatorUserId!.Value into g
                                             select new { UserId = g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
            .ToDictionaryAsync(x => x.UserId, x => x.Total, cancellationToken);

        var remHiDict = remainingHi.ToDictionary(x => x.Item.Id, x => x.Remaining);
        int offset = 0;

        foreach (var wk in assignments)
        {
            decimal quotaRem = Math.Max(0m, (wk.AllocatedQuantity ?? 0m) - existingWorkerRunTotals.GetValueOrDefault(wk.UserId, 0m));
            decimal totalAvail = remHiDict.Values.Sum();
            decimal takeTarget = Math.Min(quotaRem, totalAvail);
            if (takeTarget <= 0m) continue;

            var slices = new List<(BilletHeatingChargeItem Item, decimal Qty)>();
            decimal left = takeTarget;
            foreach (var rem in remainingHi)
            {
                if (left <= 0m) break;
                decimal avail = remHiDict[rem.Item.Id];
                if (avail <= 0m) continue;
                decimal take = Math.Min(left, avail);
                remHiDict[rem.Item.Id] = avail - take;
                left -= take;
                slices.Add((rem.Item, take));
            }
            if (slices.Count == 0) continue;

            offset++;
            string runNo = docNoGenerator != null
                ? await docNoGenerator.NextAsync(po.BranchId, po.PlantId, "RUN", now.ToString("yyyyMMdd"), 4, cancellationToken)
                : $"RUN-{now:yyyyMMdd}-{await _CountRunsAsync(context, po.BranchId, po.PlantId, cancellationToken) + offset:D4}";
            var run = new Domain.Entities.Core.ExtrusionRun
            {
                BranchId = po.BranchId,
                PlantId = po.PlantId,
                RunNo = runNo,
                PressMachineId = machineId.Value,
                DieId = dieId.Value,
                OperatorUserId = wk.UserId,
                ClaimedByUserId = wk.UserId,
                ClaimedAtUtc = now,
                StatusId = draftStatusId.Value,
                ProductionOperationId = extrusionOp.Id,
                PressBilletDiameter = slices[0].Item.BilletDiameter,
                BilletLengthMm = slices[0].Item.BilletLength,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };
            context.ExtrusionRun.Add(run);
            await context.SaveChangesAsync(cancellationToken);

            int seq = 1;
            foreach (var sl in slices)
            {
                context.ExtrusionRunItem.Add(new ExtrusionRunItem
                {
                    ExtrusionRunId = run.Id,
                    BilletHeatingChargeItemId = sl.Item.Id,
                    SequenceNo = seq++,
                    InputWeight = sl.Qty,
                    StatusId = draftStatusId.Value,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public static async Task TryGeneratePendingCoolingLogAsync(
        IApplicationDbContext context,
        int extrusionRunId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var run = await context.ExtrusionRun.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == extrusionRunId && !r.IsDelete && r.IsActive, cancellationToken);
        if (run == null) return;

        var runOp = await context.ProductionOperation.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == run.ProductionOperationId && !o.IsDelete, cancellationToken);
        var poi = runOp != null
            ? await context.ProductionOrderItem.AsNoTracking().FirstOrDefaultAsync(i => i.Id == runOp.ProductionOrderItemId && !i.IsDelete, cancellationToken)
            : null;
        if (poi == null) return;

        var coolingOp = await ResolveStageOperationAsync(context, poi.ProductionOrderId, "COOL", "Cool", "Quench", cancellationToken, productionOrderItemId: poi.Id);
        int opId = coolingOp?.Id ?? run.ProductionOperationId;
        var assignments = await ResolveStageWorkerAssignmentsAsync(context, poi.ProductionOrderId, opId, actorUserId, cancellationToken);
        bool isQuotaMode = assignments.Any(a => a.IsQuotaSplit);

        if (!isQuotaMode)
        {
            bool hasOpenCooling = await context.CoolingLog.AsNoTracking()
                .AnyAsync(c => c.ExtrusionRunId == run.Id && !c.IsDelete && !c.EndTime.HasValue, cancellationToken);
            if (hasOpenCooling) return;
        }

        decimal totalExtruded = await context.ExtrusionRunItem.AsNoTracking()
            .Where(ei => ei.ExtrusionRunId == run.Id && !ei.IsDelete)
            .SumAsync(ei => ei.OutputWeight ?? 0m, cancellationToken);
        decimal rejected = await context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionOperationId == run.ProductionOperationId && !r.IsDelete)
            .SumAsync(r => r.RejectedWeight, cancellationToken);
        decimal alreadyCooled = await context.CoolingLog.AsNoTracking()
            .Where(c => c.ExtrusionRunId == run.Id && !c.IsDelete)
            .SumAsync(c => c.CooledWeight ?? 0m, cancellationToken);

        decimal remaining = Math.Max(0m, totalExtruded - rejected - alreadyCooled);
        if (remaining <= 0m) return;

        var now = DateTime.UtcNow;

        if (!isQuotaMode)
        {
            context.CoolingLog.Add(new Domain.Entities.Core.CoolingLog
            {
                BranchId = run.BranchId,
                PlantId = run.PlantId,
                ProductionOperationId = opId,
                ExtrusionRunId = run.Id,
                MachineId = coolingOp?.MachineId,
                OperatorUserId = assignments[0].UserId,
                ClaimedByUserId = null,
                ClaimedAtUtc = null,
                InputTemperature = run.PressExitTemperature,
                CooledWeight = remaining,
                Remarks = $"Auto-generated from {run.RunNo}",
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            });
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        var existingByWorker = await context.CoolingLog.AsNoTracking()
            .Where(c => c.ProductionOperationId == opId && !c.IsDelete)
            .GroupBy(c => c.OperatorUserId)
            .Select(g => new { g.Key, Total = g.Sum(x => x.CooledWeight ?? 0m) })
            .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        decimal avail = remaining;
        foreach (var wk in assignments)
        {
            decimal quotaRem = Math.Max(0m, (wk.AllocatedQuantity ?? 0m) - existingByWorker.GetValueOrDefault(wk.UserId, 0m));
            decimal qty = Math.Min(quotaRem, avail);
            if (qty <= 0m) continue;
            avail -= qty;

            context.CoolingLog.Add(new Domain.Entities.Core.CoolingLog
            {
                BranchId = run.BranchId,
                PlantId = run.PlantId,
                ProductionOperationId = opId,
                ExtrusionRunId = run.Id,
                MachineId = coolingOp?.MachineId,
                OperatorUserId = wk.UserId,
                ClaimedByUserId = wk.UserId,
                ClaimedAtUtc = now,
                InputTemperature = run.PressExitTemperature,
                CooledWeight = qty,
                Remarks = $"Auto-generated quota split from {run.RunNo}",
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            });
        }
        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task TryGeneratePendingStretchingLogAsync(
        IApplicationDbContext context,
        int extrusionRunId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var run = await context.ExtrusionRun.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == extrusionRunId && !r.IsDelete && r.IsActive, cancellationToken);
        if (run == null) return;

        var runOp = await context.ProductionOperation.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == run.ProductionOperationId && !o.IsDelete, cancellationToken);
        var poi = runOp != null
            ? await context.ProductionOrderItem.AsNoTracking().FirstOrDefaultAsync(i => i.Id == runOp.ProductionOrderItemId && !i.IsDelete, cancellationToken)
            : null;
        if (poi == null) return;

        var stretchingOp = await ResolveStageOperationAsync(context, poi.ProductionOrderId, "STRETCH", "Stretch", null, cancellationToken, productionOrderItemId: poi.Id);
        int opId = stretchingOp?.Id ?? run.ProductionOperationId;
        int? machineId = stretchingOp?.MachineId ?? await ResolveDefaultMachineIdAsync(context, run.BranchId, run.PlantId, cancellationToken);
        if (!machineId.HasValue) return;

        var assignments = await ResolveStageWorkerAssignmentsAsync(context, poi.ProductionOrderId, opId, actorUserId, cancellationToken);
        bool isQuotaMode = assignments.Any(a => a.IsQuotaSplit);

        if (!isQuotaMode)
        {
            bool hasOpenStretching = await context.StretchingLog.AsNoTracking()
                .AnyAsync(s => s.ExtrusionRunId == run.Id && !s.IsDelete && !s.EndTime.HasValue, cancellationToken);
            if (hasOpenStretching) return;
        }

        var coolingLogs = await context.CoolingLog.AsNoTracking()
            .Where(c => c.ExtrusionRunId == run.Id && !c.IsDelete && c.EndTime.HasValue)
            .ToListAsync(cancellationToken);
        if (coolingLogs.Count == 0) return;

        decimal totalCooled = coolingLogs.Sum(c => c.CooledWeight ?? 0m);
        if (totalCooled <= 0m)
        {
            totalCooled = await context.ExtrusionRunItem.AsNoTracking()
                .Where(ei => ei.ExtrusionRunId == run.Id && !ei.IsDelete)
                .SumAsync(ei => ei.OutputWeight ?? 0m, cancellationToken);
        }

        var coolingOpIds = coolingLogs.Select(c => c.ProductionOperationId).Distinct().ToList();
        decimal rejected = coolingOpIds.Count == 0
            ? 0m
            : await context.ProductionRejection.AsNoTracking()
                .Where(r => coolingOpIds.Contains(r.ProductionOperationId) && !r.IsDelete)
                .SumAsync(r => r.RejectedWeight, cancellationToken);
        decimal alreadyStretched = await context.StretchingLog.AsNoTracking()
            .Where(s => s.ExtrusionRunId == run.Id && !s.IsDelete)
            .SumAsync(s => s.InputWeight ?? 0m, cancellationToken);

        decimal remaining = Math.Max(0m, totalCooled - rejected - alreadyStretched);
        if (remaining <= 0m) return;

        var now = DateTime.UtcNow;

        if (!isQuotaMode)
        {
            context.StretchingLog.Add(new Domain.Entities.Core.StretchingLog
            {
                BranchId = run.BranchId,
                PlantId = run.PlantId,
                ExtrusionRunId = run.Id,
                MachineId = machineId.Value,
                ProductionOperationId = opId,
                OperatorUserId = assignments[0].UserId,
                ClaimedByUserId = null,
                ClaimedAtUtc = null,
                InputWeight = remaining,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            });
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        var existingByWorker = await context.StretchingLog.AsNoTracking()
            .Where(s => s.ProductionOperationId == opId && !s.IsDelete)
            .GroupBy(s => s.OperatorUserId)
            .Select(g => new { g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
            .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        decimal avail = remaining;
        foreach (var wk in assignments)
        {
            decimal quotaRem = Math.Max(0m, (wk.AllocatedQuantity ?? 0m) - existingByWorker.GetValueOrDefault(wk.UserId, 0m));
            decimal qty = Math.Min(quotaRem, avail);
            if (qty <= 0m) continue;
            avail -= qty;

            context.StretchingLog.Add(new Domain.Entities.Core.StretchingLog
            {
                BranchId = run.BranchId,
                PlantId = run.PlantId,
                ExtrusionRunId = run.Id,
                MachineId = machineId.Value,
                ProductionOperationId = opId,
                OperatorUserId = wk.UserId,
                ClaimedByUserId = wk.UserId,
                ClaimedAtUtc = now,
                InputWeight = qty,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            });
        }
        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task TryGeneratePendingCuttingLogAsync(
        IApplicationDbContext context,
        int stretchingOperationId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var op = await context.ProductionOperation.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == stretchingOperationId && !o.IsDelete && o.IsActive, cancellationToken);
        if (op == null) return;

        var poi = await context.ProductionOrderItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == op.ProductionOrderItemId && !i.IsDelete, cancellationToken);
        if (poi == null) return;

        var cuttingOp = await ResolveStageOperationAsync(context, poi.ProductionOrderId, "CUT", "Cut", null, cancellationToken, productionOrderItemId: poi.Id);
        if (cuttingOp == null) return;

        var assignments = await ResolveStageWorkerAssignmentsAsync(context, poi.ProductionOrderId, cuttingOp.Id, actorUserId, cancellationToken);
        bool isQuotaMode = assignments.Any(a => a.IsQuotaSplit);

        if (!isQuotaMode)
        {
            bool hasOpenCutting = await context.CuttingLog.AsNoTracking()
                .AnyAsync(c => c.ProductionOperationId == cuttingOp.Id && !c.IsDelete && !c.EndTime.HasValue, cancellationToken);
            if (hasOpenCutting) return;
        }

        var batches = await context.ProductionBatch.AsNoTracking()
            .Where(b => b.ProductionOrderItemId == poi.Id && !b.IsDelete && b.Weight > 0)
            .ToListAsync(cancellationToken);
        if (batches.Count == 0) return;

        var batchIds = batches.Select(b => b.Id).ToList();
        var cutByBatch = await context.CuttingLogItem.AsNoTracking()
            .Where(ci => batchIds.Contains(ci.ProductionBatchId) && !ci.IsDelete)
            .GroupBy(ci => ci.ProductionBatchId)
            .Select(g => new { g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
            .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var rejByBatch = await context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionBatchId.HasValue && batchIds.Contains(r.ProductionBatchId.Value) && !r.IsDelete)
            .GroupBy(r => r.ProductionBatchId!.Value)
            .Select(g => new { g.Key, Total = g.Sum(x => x.RejectedWeight) })
            .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var remainingBatches = batches
            .Select(b => new { Batch = b, Remaining = Math.Max(0m, b.Weight - cutByBatch.GetValueOrDefault(b.Id, 0m) - rejByBatch.GetValueOrDefault(b.Id, 0m)) })
            .Where(x => x.Remaining > 0m)
            .ToList();
        if (remainingBatches.Count == 0) return;

        int? machineId = cuttingOp.MachineId ?? await ResolveDefaultMachineIdAsync(context, cuttingOp.BranchId, cuttingOp.PlantId, cancellationToken);
        if (!machineId.HasValue) return;

        var now = DateTime.UtcNow;

        if (!isQuotaMode)
        {
            var log = new Domain.Entities.Core.CuttingLog
            {
                BranchId = cuttingOp.BranchId,
                PlantId = cuttingOp.PlantId,
                ProductionOperationId = cuttingOp.Id,
                MachineId = machineId.Value,
                OperatorUserId = assignments[0].UserId,
                ClaimedByUserId = null,
                ClaimedAtUtc = null,
                RequiredLengthMm = poi.RequiredLengthMm,
                Remarks = "Auto-generated after Stretching",
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };
            context.CuttingLog.Add(log);
            await context.SaveChangesAsync(cancellationToken);

            foreach (var rb in remainingBatches)
            {
                context.CuttingLogItem.Add(new CuttingLogItem
                {
                    BranchId = cuttingOp.BranchId,
                    PlantId = cuttingOp.PlantId,
                    CuttingLogId = log.Id,
                    ProductionBatchId = rb.Batch.Id,
                    InputWeight = rb.Remaining,
                    OutputLengthMm = poi.RequiredLengthMm,
                    NoOfPieces = 1,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        // Mode B: Quota Split per Worker
        var existingByWorker = await (from cl in context.CuttingLog.AsNoTracking()
                                      join ci in context.CuttingLogItem.AsNoTracking() on cl.Id equals ci.CuttingLogId
                                      where cl.ProductionOperationId == cuttingOp.Id && !cl.IsDelete && !ci.IsDelete && cl.OperatorUserId.HasValue
                                      group ci by cl.OperatorUserId!.Value into g
                                      select new { UserId = g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
            .ToDictionaryAsync(x => x.UserId, x => x.Total, cancellationToken);

        var remBatchDict = remainingBatches.ToDictionary(x => x.Batch.Id, x => x.Remaining);
        foreach (var wk in assignments)
        {
            decimal quotaRem = Math.Max(0m, (wk.AllocatedQuantity ?? 0m) - existingByWorker.GetValueOrDefault(wk.UserId, 0m));
            decimal totalAvail = remBatchDict.Values.Sum();
            decimal takeTarget = Math.Min(quotaRem, totalAvail);
            if (takeTarget <= 0m) continue;

            var slices = new List<(Domain.Entities.Core.ProductionBatch Batch, decimal Qty)>();
            decimal left = takeTarget;
            foreach (var rb in remainingBatches)
            {
                if (left <= 0m) break;
                decimal avail = remBatchDict[rb.Batch.Id];
                if (avail <= 0m) continue;
                decimal take = Math.Min(left, avail);
                remBatchDict[rb.Batch.Id] = avail - take;
                left -= take;
                slices.Add((rb.Batch, take));
            }
            if (slices.Count == 0) continue;

            var log = new Domain.Entities.Core.CuttingLog
            {
                BranchId = cuttingOp.BranchId,
                PlantId = cuttingOp.PlantId,
                ProductionOperationId = cuttingOp.Id,
                MachineId = machineId.Value,
                OperatorUserId = wk.UserId,
                ClaimedByUserId = wk.UserId,
                ClaimedAtUtc = now,
                RequiredLengthMm = poi.RequiredLengthMm,
                Remarks = "Auto-generated quota split after Stretching",
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };
            context.CuttingLog.Add(log);
            await context.SaveChangesAsync(cancellationToken);

            foreach (var sl in slices)
            {
                context.CuttingLogItem.Add(new CuttingLogItem
                {
                    BranchId = cuttingOp.BranchId,
                    PlantId = cuttingOp.PlantId,
                    CuttingLogId = log.Id,
                    ProductionBatchId = sl.Batch.Id,
                    InputWeight = sl.Qty,
                    OutputLengthMm = poi.RequiredLengthMm,
                    NoOfPieces = 1,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public static async Task TryGeneratePendingOutputAsync(
        IApplicationDbContext context,
        int cuttingOperationId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        if (cuttingOperationId <= 0) return;

        var cuttingOp = await context.ProductionOperation.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == cuttingOperationId && !o.IsDelete && o.IsActive, cancellationToken);
        if (cuttingOp == null) return;

        var poi = await context.ProductionOrderItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == cuttingOp.ProductionOrderItemId && !i.IsDelete, cancellationToken);
        if (poi == null) return;

        var completedItems = await (from ci in context.CuttingLogItem.AsNoTracking()
                                    join cl in context.CuttingLog.AsNoTracking() on ci.CuttingLogId equals cl.Id
                                    where cl.ProductionOperationId == cuttingOperationId
                                          && !cl.IsDelete
                                          && cl.IsActive
                                          && !ci.IsDelete
                                          && (cl.EndTime.HasValue || cl.IsFinalConfirmation)
                                    select new { ci.ProductionBatchId, ci.NoOfPieces, OutputWeight = ci.OutputWeight ?? 0m })
            .ToListAsync(cancellationToken);

        if (completedItems.Count == 0) return;

        var pendingStatusId = await ResolveStatusIdAsync(context, cuttingOp.BranchId, "PRODUCTION_OUTPUT", new[] { "PENDING", "STAGED" }, cancellationToken);
        if (!pendingStatusId.HasValue) return;

        var pendingStatusIds = await context.StatusMaster.AsNoTracking()
            .Where(s => s.BranchId == cuttingOp.BranchId && s.StatusGroup == "PRODUCTION_OUTPUT" && (s.StatusCode == "PENDING" || s.StatusCode == "STAGED") && !s.IsDelete)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        int uomId = poi.UomId > 0
            ? poi.UomId
            : await context.Uom.AsNoTracking().Where(u => u.BranchId == cuttingOp.BranchId && !u.IsDelete).Select(u => u.Id).FirstOrDefaultAsync(cancellationToken);
        if (uomId <= 0) return;

        // Resolve assigned worker for Output/Inspection operation or fall back to Cutting operation's worker
        var qaOp = await ResolveStageOperationAsync(context, poi.ProductionOrderId, "QC", "Inspect", "Pack", cancellationToken, productionOrderItemId: poi.Id, afterSequence: cuttingOp.SequenceNo)
                   ?? await ResolveStageOperationAsync(context, poi.ProductionOrderId, "OUT", "Output", null, cancellationToken, productionOrderItemId: poi.Id, afterSequence: cuttingOp.SequenceNo);
        int targetOpId = qaOp?.Id ?? cuttingOp.Id;
        int operatorUserId = await ResolveAssignedWorkerUserIdAsync(context, poi.ProductionOrderId, targetOpId, actorUserId, cancellationToken);

        var now = DateTime.UtcNow;
        bool added = false;

        foreach (var batchGrp in completedItems.GroupBy(i => i.ProductionBatchId))
        {
            int batchId = batchGrp.Key;
            decimal totalCutPieces = batchGrp.Sum(x => (decimal)x.NoOfPieces);
            decimal totalCutWeight = batchGrp.Sum(x => x.OutputWeight);
            if (totalCutPieces <= 0m) continue;

            // Skip if there is already a PENDING/STAGED queue row for this batch
            bool hasPending = await context.ProductionOutput.AsNoTracking()
                .AnyAsync(o => o.ProductionBatchId == batchId && !o.IsDelete && pendingStatusIds.Contains(o.StatusId), cancellationToken);
            if (hasPending) continue;

            decimal alreadyOutputQty = await context.ProductionOutput.AsNoTracking()
                .Where(o => o.ProductionBatchId == batchId && !o.IsDelete)
                .SumAsync(o => o.Quantity, cancellationToken);
            decimal alreadyOutputWt = await context.ProductionOutput.AsNoTracking()
                .Where(o => o.ProductionBatchId == batchId && !o.IsDelete)
                .SumAsync(o => o.Weight, cancellationToken);
            decimal alreadyRejQty = await context.ProductionRejection.AsNoTracking()
                .Where(r => r.ProductionBatchId == batchId && !r.IsDelete)
                .SumAsync(r => r.RejectedQuantity, cancellationToken);
            decimal alreadyRejWt = await context.ProductionRejection.AsNoTracking()
                .Where(r => r.ProductionBatchId == batchId && !r.IsDelete)
                .SumAsync(r => r.RejectedWeight, cancellationToken);

            decimal remQty = Math.Max(0m, totalCutPieces - alreadyOutputQty - alreadyRejQty);
            decimal remWt = Math.Max(0m, totalCutWeight - alreadyOutputWt - alreadyRejWt);
            if (remQty <= 0m) continue;

            context.ProductionOutput.Add(new Domain.Entities.Core.ProductionOutput
            {
                BranchId = cuttingOp.BranchId,
                PlantId = cuttingOp.PlantId,
                ProductionBatchId = batchId,
                ProductionOperationId = cuttingOp.Id,
                OperatorUserId = operatorUserId,
                Quantity = remQty,
                UomId = uomId,
                Weight = remWt,
                OutputDateTime = now,
                StatusId = pendingStatusId.Value,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            });
            added = true;
        }

        if (added)
            await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task<Domain.Entities.Core.ProductionOperation?> ResolveStageOperationAsync(
        IApplicationDbContext context,
        int productionOrderId,
        string codeKeyword,
        string nameKeyword,
        string? altNameKeyword,
        CancellationToken cancellationToken, int? productionOrderItemId = null, int? afterSequence = null)
    {
        return await context.ProductionOperation.AsNoTracking()
            .Join(context.ProductionOrderItem.AsNoTracking(), o => o.ProductionOrderItemId, i => i.Id, (o, i) => new { o, i })
            .Join(context.ProcessMaster.AsNoTracking(), x => x.o.ProcessId, pm => pm.Id, (x, pm) => new { x.o, x.i, pm })
            .Where(x => !afterSequence.HasValue || x.o.SequenceNo > afterSequence.Value)
            .Where(x => !productionOrderItemId.HasValue || x.i.Id == productionOrderItemId.Value)
            .Where(x => x.i.ProductionOrderId == productionOrderId && !x.o.IsDelete && x.o.IsActive && !x.i.IsDelete
                && (x.pm.ProcessCode.Contains(codeKeyword)
                    || x.pm.ProcessName.Contains(nameKeyword)
                    || (altNameKeyword != null && x.pm.ProcessName.Contains(altNameKeyword))))
            .OrderBy(x => x.o.SequenceNo).ThenBy(x => x.o.Id)
            .Select(x => x.o)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static async Task<List<WorkerAssignment>> ResolveStageWorkerAssignmentsAsync(
        IApplicationDbContext context,
        int productionOrderId,
        int? operationId,
        int fallbackUserId,
        CancellationToken cancellationToken)
    {
        if (operationId.HasValue && operationId.Value > 0)
        {
            var jcwList = await context.JobCardWorker.AsNoTracking()
                .Where(w => w.ProductionOperationId == operationId.Value && !w.IsDelete && w.IsActive)
                .OrderBy(w => w.Id)
                .Select(w => new { w.UserId, w.AllocatedQuantity })
                .ToListAsync(cancellationToken);

            if (jcwList.Count > 0)
            {
                var quotaWorkers = jcwList.Where(w => w.AllocatedQuantity is > 0m).ToList();
                if (quotaWorkers.Count > 0)
                {
                    return quotaWorkers
                        .GroupBy(w => w.UserId)
                        .Select(g => new WorkerAssignment(g.Key, g.Sum(x => x.AllocatedQuantity!.Value), true))
                        .ToList();
                }

                return new List<WorkerAssignment> { new(jcwList[0].UserId, null, false) };
            }
        }

        int singleUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, operationId, fallbackUserId, cancellationToken);
        return new List<WorkerAssignment> { new(singleUserId, null, false) };
    }

    private static async Task<int> ResolveAssignedWorkerUserIdAsync(
        IApplicationDbContext context,
        int productionOrderId,
        int? operationId,
        int fallbackUserId,
        CancellationToken cancellationToken)
    {
        if (operationId.HasValue && operationId.Value > 0)
        {
            var jcwUser = await context.JobCardWorker.AsNoTracking()
                .Where(w => w.ProductionOperationId == operationId.Value && !w.IsDelete && w.IsActive)
                .OrderBy(w => w.Id)
                .Select(w => (int?)w.UserId)
                .FirstOrDefaultAsync(cancellationToken);
            if (jcwUser.HasValue && jcwUser.Value > 0)
                return jcwUser.Value;

            var opUser = await context.ProductionOperationOperator.AsNoTracking()
                .Where(o => o.ProductionOperationId == operationId.Value && !o.IsDelete && o.IsActive)
                .OrderBy(o => o.Id)
                .Select(o => (int?)o.UserId)
                .FirstOrDefaultAsync(cancellationToken);
            if (opUser.HasValue && opUser.Value > 0)
                return opUser.Value;
        }

        var jcLead = await context.JobCard.AsNoTracking()
            .Where(j => j.ProductionOrderId == productionOrderId && !j.IsDelete && j.AssignedUserId.HasValue)
            .OrderByDescending(j => j.Id)
            .Select(j => j.AssignedUserId)
            .FirstOrDefaultAsync(cancellationToken);

        return jcLead > 0 ? jcLead.Value : (fallbackUserId > 0 ? fallbackUserId : 1);
    }

    private static async Task<int?> ResolveStatusIdAsync(
        IApplicationDbContext context,
        int branchId,
        string statusGroup,
        string[] preferredCodes,
        CancellationToken cancellationToken)
    {
        var statuses = await context.StatusMaster.AsNoTracking()
            .Where(s => s.BranchId == branchId && s.StatusGroup == statusGroup && !s.IsDelete && s.IsActive)
            .Select(s => new { s.Id, s.StatusCode })
            .ToListAsync(cancellationToken);

        if (statuses.Count == 0 && branchId != 1)
        {
            statuses = await context.StatusMaster.AsNoTracking()
                .Where(s => s.BranchId == 1 && s.StatusGroup == statusGroup && !s.IsDelete && s.IsActive)
                .Select(s => new { s.Id, s.StatusCode })
                .ToListAsync(cancellationToken);
        }

        foreach (var code in preferredCodes)
        {
            var match = statuses.FirstOrDefault(s => string.Equals(s.StatusCode, code, StringComparison.OrdinalIgnoreCase));
            if (match != null) return match.Id;
        }
        return statuses.FirstOrDefault()?.Id;
    }

    private static async Task<int?> ResolveDefaultMachineIdAsync(
        IApplicationDbContext context,
        int branchId,
        int plantId,
        CancellationToken cancellationToken)
    {
        return await context.Machine.AsNoTracking()
            .Where(m => m.BranchId == branchId && m.PlantId == plantId && !m.IsDelete && m.IsActive)
            .OrderBy(m => m.Id)
            .Select(m => (int?)m.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public static async Task<bool> IsHeatingActuallyStartedAsync(
        IApplicationDbContext context,
        int productionOrderId,
        CancellationToken cancellationToken)
    {
        bool heatingStarted = await context.BilletHeatingCharge.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), b => b.StatusId, s => s.Id, (b, s) => new { b, s.StatusCode })
            .AnyAsync(x => x.b.ProductionOrderId == productionOrderId
                && !x.b.IsDelete
                && (x.b.StartTime.HasValue || (x.StatusCode != "DRAFT" && x.StatusCode != "CANCELLED")), cancellationToken);
        if (heatingStarted) return true;

        var opIds = await context.ProductionOperation.AsNoTracking()
            .Join(context.ProductionOrderItem.AsNoTracking(), o => o.ProductionOrderItemId, i => i.Id, (o, i) => new { o.Id, i.ProductionOrderId, o.IsDelete, iDelete = i.IsDelete })
            .Where(x => x.ProductionOrderId == productionOrderId && !x.IsDelete && !x.iDelete)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        if (opIds.Count == 0) return false;

        return await context.ExtrusionRun.AsNoTracking().AnyAsync(r => opIds.Contains(r.ProductionOperationId) && !r.IsDelete, cancellationToken)
            || await context.CoolingLog.AsNoTracking().AnyAsync(c => opIds.Contains(c.ProductionOperationId) && !c.IsDelete, cancellationToken)
            || await context.StretchingLog.AsNoTracking().AnyAsync(s => opIds.Contains(s.ProductionOperationId) && !s.IsDelete, cancellationToken)
            || await context.CuttingLog.AsNoTracking().AnyAsync(c => opIds.Contains(c.ProductionOperationId) && !c.IsDelete, cancellationToken)
            || await context.ProductionOutput.AsNoTracking().AnyAsync(o => opIds.Contains(o.ProductionOperationId) && !o.IsDelete, cancellationToken);
    }

    public static async Task<bool> IsOperationExecutionStartedAsync(
        IApplicationDbContext context,
        int operationId,
        CancellationToken cancellationToken)
    {
        bool heatingStarted = await context.BilletHeatingCharge.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), b => b.StatusId, s => s.Id, (b, s) => new { b, s.StatusCode })
            .AnyAsync(x => x.b.ProductionOperationId == operationId
                && !x.b.IsDelete
                && (x.b.StartTime.HasValue || (x.StatusCode != "DRAFT" && x.StatusCode != "CANCELLED")), cancellationToken);
        if (heatingStarted) return true;

        bool runStarted = await context.ExtrusionRun.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), r => r.StatusId, s => s.Id, (r, s) => new { r, s.StatusCode })
            .AnyAsync(x => x.r.ProductionOperationId == operationId
                && !x.r.IsDelete
                && x.StatusCode != "DRAFT" && x.StatusCode != "CANCELLED", cancellationToken);
        if (runStarted) return true;

        return await context.CoolingLog.AsNoTracking().AnyAsync(c => c.ProductionOperationId == operationId && !c.IsDelete && (c.StartTime.HasValue || c.EndTime.HasValue), cancellationToken)
            || await context.StretchingLog.AsNoTracking().AnyAsync(s => s.ProductionOperationId == operationId && !s.IsDelete && (s.StartTime.HasValue || s.EndTime.HasValue || s.IsFinalConfirmation), cancellationToken)
            || await context.CuttingLog.AsNoTracking().AnyAsync(c => c.ProductionOperationId == operationId && !c.IsDelete && (c.StartTime.HasValue || c.EndTime.HasValue || c.IsFinalConfirmation), cancellationToken)
            || await context.ProductionOutput.AsNoTracking().AnyAsync(o => o.ProductionOperationId == operationId && !o.IsDelete, cancellationToken)
            || await context.ProductionRejection.AsNoTracking().AnyAsync(r => r.ProductionOperationId == operationId && !r.IsDelete, cancellationToken);
    }

    public static async Task CascadeFromJobCardAsync(
        IApplicationDbContext context,
        int jobCardId,
        int productionOrderId,
        bool isActive,
        bool isDelete,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var draftHeatingIds = await context.BilletHeatingCharge.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), b => b.StatusId, s => s.Id, (b, s) => new { b.Id, b.ProductionOrderId, b.IsDelete, b.StartTime, s.StatusCode })
            .Where(x => x.ProductionOrderId == productionOrderId
                && !x.IsDelete
                && !x.StartTime.HasValue
                && x.StatusCode == "DRAFT")
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var draftHeating = draftHeatingIds.Count == 0
            ? new List<Domain.Entities.Core.BilletHeatingCharge>()
            : await context.BilletHeatingCharge.Where(b => draftHeatingIds.Contains(b.Id)).ToListAsync(cancellationToken);

        foreach (var b in draftHeating)
        {
            if (isDelete)
            {
                b.IsDelete = true;
                b.IsActive = false;
            }
            else if (isActive)
            {
                // Keep child IsActive non-destructively unchanged; queries dynamically hide Pending rows while parent is Inactive.
                b.OperatorUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, b.ProductionOperationId, actorUserId, cancellationToken);
                if (b.ProductionOperationId.HasValue)
                {
                    var opMachine = await context.ProductionOperation.AsNoTracking()
                        .Where(o => o.Id == b.ProductionOperationId.Value && !o.IsDelete)
                        .Select(o => o.MachineId)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (opMachine.HasValue && opMachine.Value > 0)
                        b.FurnaceMachineId = opMachine.Value;
                }
            }
            b.UpdatedBy = actorUserId;
            b.UpdatedOn = now;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task CascadeFromProductionOperationAsync(
        IApplicationDbContext context,
        int operationId,
        bool isActive,
        bool isDelete,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var op = await context.ProductionOperation.AsNoTracking()
            .Where(o => o.Id == operationId)
            .Select(o => new { o.Id, o.MachineId, o.ProductionOrderItemId })
            .FirstOrDefaultAsync(cancellationToken);

        int productionOrderId = op != null
            ? await context.ProductionOrderItem.AsNoTracking()
                .Where(i => i.Id == op.ProductionOrderItemId)
                .Select(i => i.ProductionOrderId)
                .FirstOrDefaultAsync(cancellationToken)
            : 0;

        var jcOps = await context.JobCardOperation
            .Where(j => j.ProductionOperationId == operationId && !j.IsDelete)
            .ToListAsync(cancellationToken);

        var affectedJobCardIds = jcOps.Select(j => j.JobCardId).Distinct().ToList();
        if (isDelete)
        {
            foreach (var jco in jcOps)
            {
                jco.IsDelete = true;
                jco.IsActive = false;
                jco.UpdatedBy = actorUserId;
                jco.UpdatedOn = now;
            }

            if (affectedJobCardIds.Count > 0)
            {
                await context.SaveChangesAsync(cancellationToken);
                var jobCards = await context.JobCard
                    .Where(jc => affectedJobCardIds.Contains(jc.Id) && !jc.IsDelete)
                    .ToListAsync(cancellationToken);

                foreach (var jc in jobCards)
                {
                    bool hasRemainingOp = await context.JobCardOperation.AsNoTracking()
                        .AnyAsync(j => j.JobCardId == jc.Id && !j.IsDelete, cancellationToken);
                    if (!hasRemainingOp)
                    {
                        jc.IsDelete = true;
                        jc.IsActive = false;
                        jc.UpdatedBy = actorUserId;
                        jc.UpdatedOn = now;
                    }
                }
            }
        }

        var draftHeatingIds = await context.BilletHeatingCharge.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), b => b.StatusId, s => s.Id, (b, s) => new { b.Id, b.ProductionOperationId, b.ProductionOrderId, b.IsDelete, b.StartTime, s.StatusCode })
            .Where(x => (x.ProductionOperationId == operationId || (productionOrderId > 0 && x.ProductionOrderId == productionOrderId && !x.ProductionOperationId.HasValue))
                && !x.IsDelete
                && !x.StartTime.HasValue
                && x.StatusCode == "DRAFT")
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var draftHeating = draftHeatingIds.Count == 0
            ? new List<Domain.Entities.Core.BilletHeatingCharge>()
            : await context.BilletHeatingCharge.Where(b => draftHeatingIds.Contains(b.Id)).ToListAsync(cancellationToken);

        foreach (var b in draftHeating)
        {
            if (isDelete)
            {
                b.IsDelete = true;
                b.IsActive = false;
                b.UpdatedBy = actorUserId;
                b.UpdatedOn = now;
            }
            else if (isActive)
            {
                if (op?.MachineId is > 0) b.FurnaceMachineId = op.MachineId.Value;
                if (productionOrderId > 0)
                    b.OperatorUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, operationId, actorUserId, cancellationToken);
                b.UpdatedBy = actorUserId;
                b.UpdatedOn = now;
            }
        }

        await CascadeDraftStageLogsForOperationAsync(context, operationId, op?.MachineId, productionOrderId, isActive, isDelete, actorUserId, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task CascadeDraftStageLogsForOperationAsync(
        IApplicationDbContext context,
        int operationId,
        int? machineId,
        int productionOrderId,
        bool isActive,
        bool isDelete,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var draftRunIds = await context.ExtrusionRun.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), r => r.StatusId, s => s.Id, (r, s) => new { r.Id, r.ProductionOperationId, r.IsDelete, s.StatusCode })
            .Where(x => x.ProductionOperationId == operationId && !x.IsDelete && x.StatusCode == "DRAFT")
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        var draftRuns = draftRunIds.Count == 0
            ? new List<Domain.Entities.Core.ExtrusionRun>()
            : await context.ExtrusionRun.Where(r => draftRunIds.Contains(r.Id)).ToListAsync(cancellationToken);
        foreach (var r in draftRuns)
        {
            if (isDelete) { r.IsDelete = true; r.IsActive = false; r.UpdatedBy = actorUserId; r.UpdatedOn = now; }
            else if (isActive)
            {
                if (machineId is > 0) r.PressMachineId = machineId.Value;
                if (productionOrderId > 0)
                    r.OperatorUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, operationId, actorUserId, cancellationToken);
                r.UpdatedBy = actorUserId;
                r.UpdatedOn = now;
            }
        }

        var draftCool = await context.CoolingLog
            .Where(c => c.ProductionOperationId == operationId && !c.IsDelete && !c.StartTime.HasValue && !c.EndTime.HasValue)
            .ToListAsync(cancellationToken);
        foreach (var c in draftCool)
        {
            if (isDelete) { c.IsDelete = true; c.IsActive = false; c.UpdatedBy = actorUserId; c.UpdatedOn = now; }
            else if (isActive)
            {
                if (machineId is > 0) c.MachineId = machineId.Value;
                if (productionOrderId > 0)
                    c.OperatorUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, operationId, actorUserId, cancellationToken);
                c.UpdatedBy = actorUserId;
                c.UpdatedOn = now;
            }
        }

        var draftStretch = await context.StretchingLog
            .Where(s => s.ProductionOperationId == operationId && !s.IsDelete && !s.StartTime.HasValue && !s.EndTime.HasValue && !s.IsFinalConfirmation)
            .ToListAsync(cancellationToken);
        foreach (var s in draftStretch)
        {
            if (isDelete) { s.IsDelete = true; s.IsActive = false; s.UpdatedBy = actorUserId; s.UpdatedOn = now; }
            else if (isActive)
            {
                if (machineId is > 0) s.MachineId = machineId.Value;
                if (productionOrderId > 0)
                    s.OperatorUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, operationId, actorUserId, cancellationToken);
                s.UpdatedBy = actorUserId;
                s.UpdatedOn = now;
            }
        }

        var draftCut = await context.CuttingLog
            .Where(c => c.ProductionOperationId == operationId && !c.IsDelete && !c.StartTime.HasValue && !c.EndTime.HasValue && !c.IsFinalConfirmation)
            .ToListAsync(cancellationToken);
        foreach (var c in draftCut)
        {
            if (isDelete) { c.IsDelete = true; c.IsActive = false; c.UpdatedBy = actorUserId; c.UpdatedOn = now; }
            else if (isActive)
            {
                if (machineId is > 0) c.MachineId = machineId.Value;
                if (productionOrderId > 0)
                    c.OperatorUserId = await ResolveAssignedWorkerUserIdAsync(context, productionOrderId, operationId, actorUserId, cancellationToken);
                c.UpdatedBy = actorUserId;
                c.UpdatedOn = now;
            }
        }
    }
}
