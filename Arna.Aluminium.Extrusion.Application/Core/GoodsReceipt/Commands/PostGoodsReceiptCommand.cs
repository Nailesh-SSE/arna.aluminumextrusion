using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;

public record PostGoodsReceiptCommand(int Id, int UserId = 1) : IRequest<Result>;

public class PostGoodsReceiptCommandHandler : IRequestHandler<PostGoodsReceiptCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public PostGoodsReceiptCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(PostGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        var receipt = await _context.GoodsReceipt
            .FirstOrDefaultAsync(g => g.Id == request.Id && !g.IsDelete, cancellationToken);

        if (receipt == null)
            return Result.Failure("Goods receipt not found.");

        var items = await _context.GoodsReceiptItem
            .Where(i => i.GoodsReceiptId == receipt.Id && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
            return Result.Failure("No active items found in goods receipt to post.");

        // Check if lots or QC already exist for this receipt
        var itemIds = items.Select(i => i.Id).ToList();
        var existingLots = await _context.RawMaterialLot
            .AnyAsync(l => l.GoodsReceiptItemId.HasValue && itemIds.Contains(l.GoodsReceiptItemId.Value) && !l.IsDelete, cancellationToken);

        if (existingLots)
            return Result.Failure("Goods receipt items have already been posted into inventory lots.");

        var existingQc = await _context.QualityCheck.AsNoTracking()
            .FirstOrDefaultAsync(q => q.GoodsReceiptId == receipt.Id && !q.IsDelete, cancellationToken);
        if (existingQc != null)
            return Result.Failure($"Goods receipt {receipt.GoodsReceiptNo} is already submitted to Quality Check ({existingQc.CheckNo}).");

        var qaGateCfg = await _context.Configuration.AsNoTracking()
            .FirstOrDefaultAsync(c => c.BranchId == receipt.BranchId
                                      && c.Configkey == "ENABLE_INWARD_QA_GATE"
                                      && !c.IsDelete && c.IsActive, cancellationToken);
        bool qaGateEnabled = qaGateCfg != null && string.Equals(qaGateCfg.ConfigValue, "true", StringComparison.OrdinalIgnoreCase);

        var actor = request.UserId > 0 ? request.UserId : 1;
        var now = DateTime.UtcNow;

        var itemIdsDistinct = items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemIdsDistinct.Contains(it.Id) && !it.IsDelete)
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        if (qaGateEnabled)
        {
            return await SubmitToQualityCheckAsync(receipt, items, itemMasters, actor, now, cancellationToken);
        }

        return await PostDirectlyToInventoryAsync(receipt, items, itemMasters, actor, now, cancellationToken);
    }

    private async Task<Result> SubmitToQualityCheckAsync(
        Domain.Entities.Core.GoodsReceipt receipt,
        List<GoodsReceiptItem> items,
        Dictionary<int, Domain.Entities.Core.ItemMaster> itemMasters,
        int actor,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var pendingQaGrnStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == receipt.BranchId && s.StatusGroup == "GOODS_RECEIPT" && s.StatusCode == "PENDING_QA" && !s.IsDelete, cancellationToken)
            ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.BranchId == receipt.BranchId && s.StatusGroup == "GOODS_RECEIPT" && s.StatusCode == "RECEIVED" && !s.IsDelete, cancellationToken);

        var pendingQualityStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == receipt.BranchId && s.StatusGroup == "QUALITY" && s.StatusCode == "PENDING" && !s.IsDelete, cancellationToken);

        if (pendingQualityStatus == null)
            return Result.Failure("StatusMaster entry QUALITY / PENDING was not found for this branch.");

        bool allDies = items.All(i =>
            i.DieId.HasValue ||
            (itemMasters.TryGetValue(i.ItemId, out var itm) && string.Equals(itm.ItemType, "DIE", StringComparison.OrdinalIgnoreCase)));

        var checkNoBase = $"QC-{receipt.GoodsReceiptNo}";
        var checkNo = checkNoBase;
        var suffix = 1;
        while (await _context.QualityCheck.AnyAsync(q => q.BranchId == receipt.BranchId && q.CheckNo == checkNo && !q.IsDelete, cancellationToken))
        {
            suffix++;
            checkNo = $"{checkNoBase}-{suffix}";
        }

        using var tx = await _context.BeginTransactionIfRelationalAsync(cancellationToken);
        try
        {
            var qc = new Domain.Entities.Core.QualityCheck
            {
                BranchId = receipt.BranchId,
                PlantId = receipt.PlantId,
                CheckNo = checkNo,
                CheckType = allDies ? "INWARD_DIE" : "INWARD_MATERIAL",
                GoodsReceiptId = receipt.Id,
                InspectorUserId = null,
                CheckDate = now,
                StatusId = pendingQualityStatus.Id,
                Remarks = $"Auto-queued from Goods Receipt {receipt.GoodsReceiptNo} ({items.Count} lot/line(s)).",
                IsActive = true,
                CreatedBy = actor,
                CreatedOn = now,
                UpdatedBy = actor,
                UpdatedOn = now
            };

            _context.QualityCheck.Add(qc);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var grItem in items)
            {
                itemMasters.TryGetValue(grItem.ItemId, out var itm);
                var itemType = (itm?.ItemType ?? "RAW_MATERIAL").ToUpperInvariant();
                if (grItem.DieId.HasValue)
                    itemType = "DIE";

                var qcItem = new QualityCheckItem
                {
                    QualityCheckId = qc.Id,
                    LineNo = grItem.LineNo,
                    GoodsReceiptItemId = grItem.Id,
                    RawMaterialLotId = null,
                    SampledQuantity = grItem.ReceivedQuantity,
                    AcceptedQuantity = 0m,
                    RejectedQuantity = 0m,
                    AcceptedWeightKg = null,
                    RejectedWeightKg = null,
                    StatusId = pendingQualityStatus.Id,
                    Disposition = "PENDING",
                    IsReleasedToStock = false,
                    Remarks = grItem.Remarks,
                    IsActive = true,
                    CreatedBy = actor,
                    CreatedOn = now,
                    UpdatedBy = actor,
                    UpdatedOn = now
                };

                _context.QualityCheckItem.Add(qcItem);
                await _context.SaveChangesAsync(cancellationToken);

                foreach (var param in BuildDefaultParameters(itemType, qcItem.Id, actor, now))
                    _context.QualityCheckParameter.Add(param);
            }

            if (pendingQaGrnStatus != null)
                receipt.StatusId = pendingQaGrnStatus.Id;
            receipt.UpdatedBy = actor;
            receipt.UpdatedOn = now;

            await _context.SaveChangesAsync(cancellationToken);

            if (tx != null)
                await tx.CommitAsync(cancellationToken);

            return Result.Success($"Goods receipt {receipt.GoodsReceiptNo} submitted to Quality Check ({qc.CheckNo}). Stock and lots will be created after QA approval.");
        }
        catch (Exception ex)
        {
            if (tx != null)
                await tx.RollbackAsync(cancellationToken);
            return Result.Failure($"Error queuing quality check: {ex.Message}");
        }
    }

    private async Task<Result> PostDirectlyToInventoryAsync(
        Domain.Entities.Core.GoodsReceipt receipt,
        List<GoodsReceiptItem> items,
        Dictionary<int, Domain.Entities.Core.ItemMaster> itemMasters,
        int actor,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var activeStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == receipt.BranchId && s.StatusGroup == "LOT_STATUS" && s.StatusCode == "ACTIVE" && !s.IsDelete && s.IsActive, cancellationToken)
            ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusCode == "ACTIVE" && !s.IsDelete && s.IsActive, cancellationToken)
            ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => !s.IsDelete && s.IsActive, cancellationToken);

        var completedStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == receipt.BranchId && s.StatusGroup == "GOODS_RECEIPT" && (s.StatusCode == "POSTED" || s.StatusCode == "COMPLETED") && !s.IsDelete && s.IsActive, cancellationToken)
            ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusCode == "POSTED" && !s.IsDelete && s.IsActive, cancellationToken)
            ?? activeStatus;

        var defaultWarehouse = await _context.Warehouse.AsNoTracking()
            .FirstOrDefaultAsync(w => w.BranchId == receipt.BranchId && w.PlantId == receipt.PlantId && !w.IsDelete && w.IsActive, cancellationToken);

        using var tx = await _context.BeginTransactionIfRelationalAsync(cancellationToken);
        try
        {
            int lotIndex = 1;
            foreach (var item in items)
            {
                itemMasters.TryGetValue(item.ItemId, out var itm);
                var itemType = (itm?.ItemType ?? "RAW_MATERIAL").ToUpperInvariant();
                if (item.DieId.HasValue)
                    itemType = "DIE";

                if (itemType == "DIE")
                {
                    if (item.DieId.HasValue)
                    {
                        var die = await _context.DieMaster.FirstOrDefaultAsync(d => d.Id == item.DieId.Value && !d.IsDelete, cancellationToken);
                        if (die != null)
                        {
                            die.SupplierId ??= receipt.SupplierId;
                            die.IsQaVerified = true;
                            die.UpdatedBy = actor;
                            die.UpdatedOn = now;
                        }
                    }
                    continue;
                }

                var warehouseId = item.WarehouseId ?? defaultWarehouse?.Id ?? 1;
                if (itemType == "PACKING")
                {
                    _context.StockBalance.Add(new Domain.Entities.Core.StockBalance
                    {
                        BranchId = receipt.BranchId,
                        PlantId = receipt.PlantId,
                        WarehouseId = warehouseId,
                        WarehouseLocationId = item.WarehouseLocationId,
                        ItemId = item.ItemId,
                        RawMaterialLotId = null,
                        Quantity = item.ReceivedQuantity,
                        WeightKg = item.ReceivedWeightKg ?? 0,
                        ReservedQuantity = 0,
                        ReservedWeightKg = 0,
                        UomId = item.UomId,
                        LastMovementDate = now,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = now,
                        UpdatedBy = actor,
                        UpdatedOn = now
                    });
                    continue;
                }

                var heat = string.IsNullOrWhiteSpace(item.HeatNumber) ? $"GEN-{now:yyyyMMdd}-{item.Id}" : item.HeatNumber.Trim();
                var lotNumber = $"LOT-{receipt.PlantId}-{now:yyMMdd}-{item.Id:D3}-{lotIndex++}";

                var lot = new Domain.Entities.Core.RawMaterialLot
                {
                    BranchId = receipt.BranchId,
                    PlantId = receipt.PlantId,
                    LotNumber = lotNumber,
                    GoodsReceiptItemId = item.Id,
                    ItemId = item.ItemId,
                    AlloyId = item.AlloyId ?? 1,
                    HeatNumber = heat,
                    SourceType = "PURCHASED",
                    SupplierId = receipt.SupplierId,
                    DiameterMm = item.DiameterMm,
                    CutLengthMm = item.LengthMm,
                    ReceivedPieces = item.ReceivedQuantity,
                    CurrentPieces = item.ReceivedQuantity,
                    ReceivedWeightKg = item.ReceivedWeightKg ?? 0,
                    CurrentWeightKg = item.ReceivedWeightKg ?? 0,
                    StatusId = activeStatus?.Id ?? receipt.StatusId,
                    Remarks = item.Remarks,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actor,
                    CreatedOn = now,
                    UpdatedBy = actor,
                    UpdatedOn = now
                };

                _context.RawMaterialLot.Add(lot);
                await _context.SaveChangesAsync(cancellationToken);

                _context.StockBalance.Add(new Domain.Entities.Core.StockBalance
                {
                    BranchId = receipt.BranchId,
                    PlantId = receipt.PlantId,
                    WarehouseId = warehouseId,
                    WarehouseLocationId = item.WarehouseLocationId,
                    ItemId = item.ItemId,
                    RawMaterialLotId = lot.Id,
                    Quantity = item.ReceivedQuantity,
                    WeightKg = item.ReceivedWeightKg ?? 0,
                    ReservedQuantity = 0,
                    ReservedWeightKg = 0,
                    UomId = item.UomId,
                    LastMovementDate = now,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actor,
                    CreatedOn = now,
                    UpdatedBy = actor,
                    UpdatedOn = now
                });
            }

            if (completedStatus != null)
                receipt.StatusId = completedStatus.Id;

            receipt.UpdatedBy = actor;
            receipt.UpdatedOn = now;

            await _context.SaveChangesAsync(cancellationToken);
            if (tx != null)
                await tx.CommitAsync(cancellationToken);

            return Result.Success("Goods receipt posted successfully. Inventory lots and stock balances created.");
        }
        catch (Exception ex)
        {
            if (tx != null)
                await tx.RollbackAsync(cancellationToken);
            return Result.Failure($"Error posting goods receipt: {ex.Message}");
        }
    }

    private static List<QualityCheckParameter> BuildDefaultParameters(string itemType, int qcItemId, int actor, DateTime now)
    {
        var specs = itemType switch
        {
            "DIE" => new (string Name, string Spec)[]
            {
                ("H13 Heat Treatment Hardness", "46 - 50 HRC"),
                ("CMM Cavity / Aperture Accuracy", "+/- 0.05 mm"),
                ("Ultrasonic Crack & Stress Test", "Zero internal flaws"),
                ("Nitriding Case Depth", "0.18 - 0.25 mm")
            },
            "PACKING" => new (string Name, string Spec)[]
            {
                ("Physical Integrity & Dryness", "Dry, undamaged"),
                ("Grade / GSM / Size Spec", "Matches PO Spec")
            },
            _ => new (string Name, string Spec)[]
            {
                ("Spectrometer Chemical Alloy Match", "Within AA tolerance"),
                ("Ultrasonic Porosity / Crack Check", "No internal piping / cracks"),
                ("Surface Finish & Straightness", "No deep oxide / clean billets"),
                ("Billet Diameter & Cut Length", "Within press tolerance"),
                ("Mill Test Certificate (MTC)", "Verified against Heat No")
            }
        };

        return specs.Select(s => new QualityCheckParameter
        {
            QualityCheckItemId = qcItemId,
            ParameterName = s.Name,
            ExpectedSpec = s.Spec,
            MeasuredValue = string.Empty,
            IsPassed = true,
            IsActive = true,
            CreatedBy = actor,
            CreatedOn = now,
            UpdatedBy = actor,
            UpdatedOn = now
        }).ToList();
    }
}
