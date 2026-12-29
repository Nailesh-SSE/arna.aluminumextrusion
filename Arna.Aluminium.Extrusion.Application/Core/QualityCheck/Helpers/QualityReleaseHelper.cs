using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Helpers;

public static class QualityReleaseHelper
{
    public static decimal ComputeProportionalWeight(
        Domain.Entities.Core.GoodsReceiptItem grItem,
        decimal subsetQuantity,
        decimal fallbackUnitWeight = 0m)
    {
        if (subsetQuantity <= 0m)
            return 0m;

        if (!grItem.ReceivedWeightKg.HasValue || grItem.ReceivedWeightKg.Value <= 0m)
            return fallbackUnitWeight > 0m ? Math.Round(subsetQuantity * fallbackUnitWeight, 6) : 0m;

        if (grItem.ReceivedQuantity <= 0m || subsetQuantity >= grItem.ReceivedQuantity)
            return grItem.ReceivedWeightKg.Value;

        return Math.Round((grItem.ReceivedWeightKg.Value / grItem.ReceivedQuantity) * subsetQuantity, 6);
    }

    public static async Task<Result> ReleaseLineToInventoryAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.QualityCheck qc,
        QualityCheckItem qcItem,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        if (qcItem.IsReleasedToStock)
            return Result.Success("Line has already been released.");

        if (qcItem.AcceptedQuantity <= 0m)
            return Result.Failure($"Line {qcItem.LineNo} has zero accepted quantity and cannot be released.");

        if (!qcItem.GoodsReceiptItemId.HasValue)
            return Result.Failure($"Line {qcItem.LineNo} has no linked Goods Receipt item.");

        var grItem = await context.GoodsReceiptItem
            .FirstOrDefaultAsync(i => i.Id == qcItem.GoodsReceiptItemId.Value && !i.IsDelete, cancellationToken);
        if (grItem == null)
            return Result.Failure($"Goods Receipt item {qcItem.GoodsReceiptItemId.Value} was not found.");

        var gr = await context.GoodsReceipt
            .FirstOrDefaultAsync(g => g.Id == grItem.GoodsReceiptId && !g.IsDelete, cancellationToken);
        if (gr == null)
            return Result.Failure("Parent Goods Receipt was not found.");

        var item = await context.ItemMaster
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == grItem.ItemId && !i.IsDelete, cancellationToken);
        if (item == null)
            return Result.Failure($"Item {grItem.ItemId} was not found.");

        var now = DateTime.UtcNow;
        var itemType = (item.ItemType ?? "RAW_MATERIAL").ToUpperInvariant();

        if (itemType == "DIE" || grItem.DieId.HasValue)
        {
            if (!grItem.DieId.HasValue)
                return Result.Failure($"Line {qcItem.LineNo} is a DIE item without a selected DieMaster record.");

            var die = await context.DieMaster
                .FirstOrDefaultAsync(d => d.Id == grItem.DieId.Value && !d.IsDelete, cancellationToken);
            if (die == null)
                return Result.Failure($"Die record {grItem.DieId.Value} was not found.");

            die.IsQaVerified = true;
            die.SupplierId ??= gr.SupplierId;
            die.UpdatedBy = actorUserId;
            die.UpdatedOn = now;

            var dieActiveStatus = await context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => (s.BranchId == gr.BranchId || s.BranchId == 1) && s.StatusGroup == "DIE" && s.StatusCode == "ACTIVE" && !s.IsDelete, cancellationToken);
            if (dieActiveStatus != null && die.StatusId <= 0)
                die.StatusId = dieActiveStatus.Id;

            await EnsureDiePreparationQueuedForVendorDieAsync(context, die, qc.CheckNo, actorUserId, cancellationToken);

            qcItem.IsReleasedToStock = true;
            qcItem.UpdatedBy = actorUserId;
            qcItem.UpdatedOn = now;

            await context.SaveChangesAsync(cancellationToken);
            return Result.Success($"Die {die.DieCode} verified and released to Tool Room / Die Preparation.");
        }

        if (!grItem.WarehouseId.HasValue || grItem.WarehouseId.Value <= 0)
            return Result.Failure($"Line {qcItem.LineNo} does not have a destination warehouse.");

        var acceptedWeight = qcItem.AcceptedWeightKg ?? ComputeProportionalWeight(grItem, qcItem.AcceptedQuantity);

        if (itemType == "PACKING")
        {
            var existingStock = await context.StockBalance.FirstOrDefaultAsync(s =>
                !s.IsDelete && s.IsActive
                && s.BranchId == gr.BranchId
                && s.PlantId == gr.PlantId
                && s.WarehouseId == grItem.WarehouseId.Value
                && s.WarehouseLocationId == grItem.WarehouseLocationId
                && s.ItemId == grItem.ItemId
                && s.RawMaterialLotId == null, cancellationToken);

            if (existingStock != null)
            {
                existingStock.Quantity += qcItem.AcceptedQuantity;
                existingStock.WeightKg = (existingStock.WeightKg ?? 0m) + acceptedWeight;
                existingStock.LastMovementDate = now;
                existingStock.UpdatedBy = actorUserId;
                existingStock.UpdatedOn = now;
            }
            else
            {
                context.StockBalance.Add(new Domain.Entities.Core.StockBalance
                {
                    BranchId = gr.BranchId,
                    PlantId = gr.PlantId,
                    WarehouseId = grItem.WarehouseId.Value,
                    WarehouseLocationId = grItem.WarehouseLocationId,
                    ItemId = grItem.ItemId,
                    RawMaterialLotId = null,
                    Quantity = qcItem.AcceptedQuantity,
                    WeightKg = acceptedWeight,
                    ReservedQuantity = 0m,
                    ReservedWeightKg = 0m,
                    UomId = grItem.UomId,
                    LastMovementDate = now,
                    IsActive = true,
                    CreatedBy = actorUserId,
                    CreatedOn = now,
                    UpdatedBy = actorUserId,
                    UpdatedOn = now
                });
            }

            qcItem.IsReleasedToStock = true;
            qcItem.UpdatedBy = actorUserId;
            qcItem.UpdatedOn = now;

            await context.SaveChangesAsync(cancellationToken);
            return Result.Success($"Line {qcItem.LineNo} ({item.ItemName}) released to Stock Balance.");
        }

        // Default RAW_MATERIAL lot-tracked release
        if (!grItem.AlloyId.HasValue || grItem.AlloyId.Value <= 0)
            return Result.Failure($"Line {qcItem.LineNo} requires an Alloy before releasing a Raw Material Lot.");

        if (string.IsNullOrWhiteSpace(grItem.HeatNumber))
            return Result.Failure($"Line {qcItem.LineNo} requires a Heat Number before releasing a Raw Material Lot.");

        var activeLotStatus = await context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => (s.BranchId == gr.BranchId || s.BranchId == 1) && s.StatusGroup == "LOT_STATUS" && s.StatusCode == "ACTIVE" && !s.IsDelete, cancellationToken);
        if (activeLotStatus == null)
            return Result.Failure("StatusMaster entry LOT_STATUS / ACTIVE was not found for this branch.");

        var baseLotNumber = $"LOT-{gr.GoodsReceiptNo}-L{grItem.LineNo}";
        var lotNumber = baseLotNumber;
        var suffix = 1;
        while (await context.RawMaterialLot.AnyAsync(l => l.BranchId == gr.BranchId && l.LotNumber == lotNumber && !l.IsDelete, cancellationToken))
        {
            suffix++;
            lotNumber = $"{baseLotNumber}-{suffix}";
        }

        var lot = new Domain.Entities.Core.RawMaterialLot
        {
            BranchId = gr.BranchId,
            PlantId = gr.PlantId,
            LotNumber = lotNumber,
            GoodsReceiptItemId = grItem.Id,
            ItemId = grItem.ItemId,
            AlloyId = grItem.AlloyId.Value,
            HeatNumber = grItem.HeatNumber.Trim(),
            SourceType = "INWARD_GRN",
            SupplierId = gr.SupplierId,
            DiameterMm = grItem.DiameterMm,
            CutLengthMm = grItem.LengthMm,
            ReceivedPieces = qcItem.AcceptedQuantity,
            CurrentPieces = qcItem.AcceptedQuantity,
            ReceivedWeightKg = acceptedWeight,
            CurrentWeightKg = acceptedWeight,
            StatusId = activeLotStatus.Id,
            Remarks = $"QA Verified via {qc.CheckNo} ({qcItem.Disposition})",
            IsActive = true,
            CreatedBy = actorUserId,
            CreatedOn = now,
            UpdatedBy = actorUserId,
            UpdatedOn = now
        };

        context.RawMaterialLot.Add(lot);
        await context.SaveChangesAsync(cancellationToken);

        context.StockBalance.Add(new Domain.Entities.Core.StockBalance
        {
            BranchId = gr.BranchId,
            PlantId = gr.PlantId,
            WarehouseId = grItem.WarehouseId.Value,
            WarehouseLocationId = grItem.WarehouseLocationId,
            ItemId = grItem.ItemId,
            RawMaterialLotId = lot.Id,
            Quantity = qcItem.AcceptedQuantity,
            WeightKg = acceptedWeight,
            ReservedQuantity = 0m,
            ReservedWeightKg = 0m,
            UomId = grItem.UomId,
            LastMovementDate = now,
            IsActive = true,
            CreatedBy = actorUserId,
            CreatedOn = now,
            UpdatedBy = actorUserId,
            UpdatedOn = now
        });

        qcItem.RawMaterialLotId = lot.Id;
        qcItem.IsReleasedToStock = true;
        qcItem.UpdatedBy = actorUserId;
        qcItem.UpdatedOn = now;

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success($"Lot {lot.LotNumber} released to ACTIVE inventory.");
    }

    public static async Task<Domain.Entities.Core.InwardReturn?> EnsureInwardReturnForRejectedLineAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.QualityCheck qc,
        QualityCheckItem qcItem,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        if (qcItem.RejectedQuantity <= 0m)
            return null;

        if (qcItem.Disposition != "RETURN_TO_VENDOR" && qcItem.Disposition != "PARTIAL_ACCEPT_AND_RETURN")
            return null;

        var existingLine = await context.InwardReturnItem
            .AsNoTracking()
            .FirstOrDefaultAsync(ri => ri.QualityCheckItemId == qcItem.Id && !ri.IsDelete, cancellationToken);
        if (existingLine != null)
            return await context.InwardReturn.FirstOrDefaultAsync(r => r.Id == existingLine.InwardReturnId && !r.IsDelete, cancellationToken);

        if (!qc.GoodsReceiptId.HasValue || !qcItem.GoodsReceiptItemId.HasValue)
            return null;

        var gr = await context.GoodsReceipt.AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == qc.GoodsReceiptId.Value && !g.IsDelete, cancellationToken);
        var grItem = await context.GoodsReceiptItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == qcItem.GoodsReceiptItemId.Value && !i.IsDelete, cancellationToken);
        if (gr == null || grItem == null)
            return null;

        var item = await context.ItemMaster.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == grItem.ItemId && !i.IsDelete, cancellationToken);
        var isDie = (item?.ItemType ?? "").Equals("DIE", StringComparison.OrdinalIgnoreCase) || grItem.DieId.HasValue;
        var returnType = isDie ? "DIE_VENDOR_RETURN" : "MATERIAL_RETURN";

        var draftStatus = await context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => (s.BranchId == qc.BranchId || s.BranchId == 1) && s.StatusGroup == "INWARD_RETURN" && s.StatusCode == "DRAFT" && !s.IsDelete, cancellationToken);
        if (draftStatus == null)
            return null;

        var now = DateTime.UtcNow;
        var returnDoc = await context.InwardReturn
            .FirstOrDefaultAsync(r => r.QualityCheckId == qc.Id
                                      && r.ReturnType == returnType
                                      && r.StatusId == draftStatus.Id
                                      && !r.IsDelete, cancellationToken);

        if (returnDoc == null)
        {
            var baseReturnNo = $"RET-{qc.CheckNo}";
            var returnNo = baseReturnNo;
            var suffix = 1;
            while (await context.InwardReturn.AnyAsync(r => r.BranchId == qc.BranchId && r.ReturnNo == returnNo && !r.IsDelete, cancellationToken))
            {
                suffix++;
                returnNo = $"{baseReturnNo}-{suffix}";
            }

            returnDoc = new Domain.Entities.Core.InwardReturn
            {
                BranchId = qc.BranchId,
                PlantId = qc.PlantId,
                ReturnNo = returnNo,
                ReturnType = returnType,
                QualityCheckId = qc.Id,
                SupplierId = gr.SupplierId,
                ReturnDate = now,
                StatusId = draftStatus.Id,
                Remarks = $"Auto-generated from QA Check {qc.CheckNo} (GRN {gr.GoodsReceiptNo}).",
                IsActive = true,
                CreatedBy = actorUserId,
                CreatedOn = now,
                UpdatedBy = actorUserId,
                UpdatedOn = now
            };

            context.InwardReturn.Add(returnDoc);
            await context.SaveChangesAsync(cancellationToken);
        }

        var maxLineNo = await context.InwardReturnItem
            .Where(i => i.InwardReturnId == returnDoc.Id && !i.IsDelete)
            .Select(i => (int?)i.LineNo)
            .MaxAsync(cancellationToken) ?? 0;

        var rejectedWeight = qcItem.RejectedWeightKg ?? ComputeProportionalWeight(grItem, qcItem.RejectedQuantity);

        context.InwardReturnItem.Add(new InwardReturnItem
        {
            InwardReturnId = returnDoc.Id,
            LineNo = maxLineNo + 1,
            QualityCheckItemId = qcItem.Id,
            RawMaterialLotId = qcItem.RawMaterialLotId,
            ReturnQuantity = qcItem.RejectedQuantity,
            ReturnWeightKg = rejectedWeight,
            ReasonCodeId = qcItem.ReasonCodeId,
            Remarks = qcItem.Remarks ?? $"Rejected during QA {qc.CheckNo}",
            IsActive = true,
            CreatedBy = actorUserId,
            CreatedOn = now,
            UpdatedBy = actorUserId,
            UpdatedOn = now
        });

        await context.SaveChangesAsync(cancellationToken);
        return returnDoc;
    }

    public static async Task SyncGoodsReceiptStatusFromQualityAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.QualityCheck qc,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        if (!qc.GoodsReceiptId.HasValue)
            return;

        var gr = await context.GoodsReceipt
            .FirstOrDefaultAsync(g => g.Id == qc.GoodsReceiptId.Value && !g.IsDelete, cancellationToken);
        if (gr == null)
            return;

        var lines = await context.QualityCheckItem
            .AsNoTracking()
            .Where(i => i.QualityCheckId == qc.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);
        if (lines.Count == 0)
            return;

        var anyAccepted = lines.Any(l => l.AcceptedQuantity > 0m);
        var anyRejected = lines.Any(l => l.RejectedQuantity > 0m);
        var allReleased = lines.Where(l => l.AcceptedQuantity > 0m).All(l => l.IsReleasedToStock);

        string targetCode;
        if (anyAccepted && !anyRejected && allReleased)
            targetCode = "POSTED";
        else if (anyAccepted && (anyRejected || !allReleased))
            targetCode = "PARTIAL_POSTED";
        else if (!anyAccepted && anyRejected)
            targetCode = "QA_REJECTED";
        else
            targetCode = "PENDING_QA";

        var targetStatus = await context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => (s.BranchId == gr.BranchId || s.BranchId == 1) && s.StatusGroup == "GOODS_RECEIPT" && s.StatusCode == targetCode && !s.IsDelete, cancellationToken);

        if (targetStatus == null && targetCode == "PARTIAL_POSTED")
        {
            targetStatus = await context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => (s.BranchId == gr.BranchId || s.BranchId == 1) && s.StatusGroup == "GOODS_RECEIPT" && s.StatusCode == "POSTED" && !s.IsDelete, cancellationToken);
        }

        if (targetStatus != null && gr.StatusId != targetStatus.Id)
        {
            gr.StatusId = targetStatus.Id;
            gr.UpdatedBy = actorUserId;
            gr.UpdatedOn = DateTime.UtcNow;
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task EnsureDiePreparationQueuedForVendorDieAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieMaster die,
        string qcNo,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var closedPrepStatusIds = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "DIE_PREPARATION" && (s.StatusCode == "COMPLETED" || s.StatusCode == "TRIAL_READY" || s.StatusCode == "CANCELLED") && !s.IsDelete)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var openPrepExists = await context.DiePreparation.AsNoTracking()
            .Where(dp => dp.DieId == die.Id && !dp.IsDelete && !closedPrepStatusIds.Contains(dp.StatusId))
            .AnyAsync(cancellationToken);
        if (openPrepExists)
            return;

        var prepStatus = await context.StatusMaster.AsNoTracking()
            .Where(s => (s.BranchId == die.BranchId || s.BranchId == 1) && s.StatusGroup == "DIE_PREPARATION" && !s.IsDelete && s.IsActive)
            .OrderBy(s => s.StatusCode == "PENDING" ? 0 : (s.StatusCode == "IN_PROGRESS" ? 1 : 2))
            .FirstOrDefaultAsync(cancellationToken);
        if (prepStatus == null)
            return;

        var now = DateTime.UtcNow;
        var prepNo = $"DP-QA-{die.DieCode}";
        if (await context.DiePreparation.AnyAsync(dp => dp.BranchId == die.BranchId && dp.PreparationNo == prepNo && !dp.IsDelete, cancellationToken))
            prepNo = $"DP-QA-{die.DieCode}-{now:yyyyMMddHHmmss}";

        var prep = new Domain.Entities.Core.DiePreparation
        {
            BranchId = die.BranchId,
            PlantId = die.PlantId,
            PreparationNo = prepNo,
            DieId = die.Id,
            PreparedByUserId = actorUserId > 0 ? actorUserId : 1,
            WorkDescription = $"Auto-queued from Vendor Die Inward QA ({qcNo}). Initial toolroom inspection & preheat before trial.",
            StartDate = now,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = prepStatus.Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = actorUserId,
            CreatedOn = now,
            UpdatedBy = actorUserId,
            UpdatedOn = now
        };

        context.DiePreparation.Add(prep);
        await context.SaveChangesAsync(cancellationToken);
    }
}
