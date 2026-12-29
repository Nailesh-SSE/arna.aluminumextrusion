using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder;

internal static class ProductionOrderMaterialHelper
{
    /// <summary>
    /// Ensures idempotent Pending MaterialRequest (BOM-expanded) and Pending MaterialReservation rows exist for a saved ProductionOrder.
    /// </summary>
    public static async Task<(Domain.Entities.Core.MaterialRequest? Request, bool CreatedNew)> EnsurePendingMaterialRequestAndReservationAsync(
        IApplicationDbContext context,
        IStatusLookupService? statusLookup,
        Domain.Entities.Core.ProductionOrder order,
        int actorUserId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        var existingReq = await context.MaterialRequest
            .FirstOrDefaultAsync(m => m.ProductionOrderId == order.Id && !m.IsDelete, cancellationToken);

        if (existingReq != null)
        {
            return (existingReq, false);
        }

        var poItems = await context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete && i.IsActive)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (poItems.Count == 0)
        {
            return (null, false);
        }

        int? reqStatusId = statusLookup != null
            ? (await statusLookup.GetStatusIdAsync(order.BranchId, StatusConstants.Groups.MaterialRequest, StatusConstants.Codes.Pending, cancellationToken)
               ?? await statusLookup.GetStatusIdAsync(order.BranchId, StatusConstants.Groups.MaterialRequest, StatusConstants.Codes.Draft, cancellationToken))
            : await context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == StatusConstants.Groups.MaterialRequest
                            && (s.StatusCode == StatusConstants.Codes.Pending || s.StatusCode == StatusConstants.Codes.Draft)
                            && !s.IsDelete && s.IsActive
                            && (s.BranchId == order.BranchId || s.BranchId == 1))
                .OrderByDescending(s => s.StatusCode == StatusConstants.Codes.Pending)
                .ThenByDescending(s => s.BranchId == order.BranchId)
                .Select(s => (int?)s.Id)
                .FirstOrDefaultAsync(cancellationToken);

        if (!reqStatusId.HasValue || reqStatusId.Value <= 0)
        {
            return (null, false);
        }

        var nowUtc = DateTime.UtcNow;
        int actor = actorUserId > 0 ? actorUserId : 1;
        string reqNo;
        if (docNoGenerator != null)
        {
            reqNo = await docNoGenerator.NextAsync(order.BranchId, order.PlantId, "MRQ", nowUtc.ToString("yyyyMM"), 4, cancellationToken);
        }
        else
        {
            var count = await context.MaterialRequest.AsNoTracking()
                .CountAsync(m => m.BranchId == order.BranchId && m.PlantId == order.PlantId, cancellationToken);
            reqNo = $"MRQ-{nowUtc:yyyyMM}-{(count + 1):D4}";
        }

        var materialRequest = new Domain.Entities.Core.MaterialRequest
        {
            BranchId = order.BranchId,
            PlantId = order.PlantId,
            RequestNo = reqNo,
            ProductionOrderId = order.Id,
            RequestedByUserId = actor,
            RequestDate = nowUtc.Date,
            StatusId = reqStatusId.Value,
            Remarks = $"Auto-generated requirement for Production Order #{order.ProductionOrderNo}",
            IsActive = true,
            IsDelete = false,
            CreatedBy = actor,
            CreatedOn = nowUtc,
            UpdatedBy = actor,
            UpdatedOn = nowUtc
        };

        context.MaterialRequest.Add(materialRequest);
        await context.SaveChangesAsync(cancellationToken);

        var itemIdsNeedingDefaultBom = poItems
            .Where(i => !i.BOMId.HasValue || i.BOMId.Value <= 0)
            .Select(i => i.ItemId)
            .Distinct()
            .ToList();

        var defaultBomByItem = itemIdsNeedingDefaultBom.Count > 0
            ? await context.BillOfMaterial.AsNoTracking()
                .Where(b => itemIdsNeedingDefaultBom.Contains(b.ParentItemId) && b.IsDefault && !b.IsDelete && b.IsActive)
                .GroupBy(b => b.ParentItemId)
                .Select(g => new { ItemId = g.Key, BomId = g.First().Id })
                .ToDictionaryAsync(x => x.ItemId, x => x.BomId, cancellationToken)
            : new Dictionary<int, int>();

        var resolvedBomIds = poItems
            .Select(i => i.BOMId is > 0 ? i.BOMId.Value : (defaultBomByItem.TryGetValue(i.ItemId, out var dbId) ? dbId : 0))
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        var bomItemsLookup = resolvedBomIds.Count > 0
            ? (await context.BillOfMaterialItem.AsNoTracking()
                .Where(b => resolvedBomIds.Contains(b.BillOfMaterialId) && !b.IsDelete && b.IsActive)
                .ToListAsync(cancellationToken))
                .ToLookup(b => b.BillOfMaterialId)
            : Enumerable.Empty<BillOfMaterialItem>().ToLookup(b => b.BillOfMaterialId);

        int lineNo = 1;
        var createdRequestItems = new List<MaterialRequestItem>();

        foreach (var poItem in poItems)
        {
            int effectiveBomId = poItem.BOMId is > 0 ? poItem.BOMId.Value : (defaultBomByItem.TryGetValue(poItem.ItemId, out var dbId) ? dbId : 0);
            var bomComponents = effectiveBomId > 0 ? bomItemsLookup[effectiveBomId].ToList() : new List<BillOfMaterialItem>();

            if (bomComponents.Count > 0)
            {
                foreach (var bComp in bomComponents)
                {
                    decimal baseWeight = poItem.PlannedQuantity * bComp.QuantityPerBase;
                    decimal scrapMultiplier = 1m + (bComp.ScrapPercent / 100m);
                    decimal totalWeight = Math.Round(baseWeight * scrapMultiplier, 2);

                    createdRequestItems.Add(new MaterialRequestItem
                    {
                        MaterialRequestId = materialRequest.Id,
                        LineNo = lineNo++,
                        ProductionOrderItemId = poItem.Id,
                        BillOfMaterialItemId = bComp.Id,
                        ItemId = bComp.ComponentItemId,
                        AlloyId = bComp.AlloyId ?? poItem.AlloyId,
                        RequestedQuantity = poItem.PlannedQuantity,
                        UomId = bComp.UomId > 0 ? bComp.UomId : poItem.UomId,
                        RequestedWeight = totalWeight > 0 ? totalWeight : null,
                        RequiredByProcessId = bComp.IssueStageProcessId,
                        RequiredByDate = order.PlannedStartDateTime ?? nowUtc.Date,
                        Priority = 1,
                        Remarks = $"Auto-generated BOM requirement for PO Line #{poItem.LineNo}",
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = nowUtc,
                        UpdatedBy = actor,
                        UpdatedOn = nowUtc
                    });
                }
            }
            else
            {
                createdRequestItems.Add(new MaterialRequestItem
                {
                    MaterialRequestId = materialRequest.Id,
                    LineNo = lineNo++,
                    ProductionOrderItemId = poItem.Id,
                    ItemId = poItem.ItemId,
                    AlloyId = poItem.AlloyId,
                    RequestedQuantity = poItem.PlannedQuantity,
                    UomId = poItem.UomId,
                    RequestedWeight = poItem.PlannedQuantity,
                    RequiredByDate = order.PlannedStartDateTime ?? nowUtc.Date,
                    Priority = 1,
                    Remarks = $"Direct requirement for PO Line #{poItem.LineNo}",
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = actor,
                    CreatedOn = nowUtc,
                    UpdatedBy = actor,
                    UpdatedOn = nowUtc
                });
            }
        }

        if (createdRequestItems.Count > 0)
        {
            context.MaterialRequestItem.AddRange(createdRequestItems);
            await context.SaveChangesAsync(cancellationToken);

            // Create matching Pending MaterialReservation placeholders (ReservedQuantity = 0 until allocated)
            int defaultWarehouseId = await context.Warehouse.AsNoTracking()
                .Where(w => w.BranchId == order.BranchId && !w.IsDelete && w.IsActive)
                .OrderByDescending(w => w.PlantId == order.PlantId)
                .Select(w => w.Id)
                .FirstOrDefaultAsync(cancellationToken);

            int? pendingResStatusId = statusLookup != null
                ? await statusLookup.GetStatusIdAsync(order.BranchId, StatusConstants.Groups.MaterialReservation, StatusConstants.Codes.Pending, cancellationToken)
                : await context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.MaterialReservation
                                && s.StatusCode == StatusConstants.Codes.Pending
                                && !s.IsDelete && s.IsActive
                                && (s.BranchId == order.BranchId || s.BranchId == 1))
                    .OrderByDescending(s => s.BranchId == order.BranchId)
                    .Select(s => (int?)s.Id)
                    .FirstOrDefaultAsync(cancellationToken);

            if (defaultWarehouseId > 0 && pendingResStatusId.HasValue && pendingResStatusId.Value > 0)
            {
                foreach (var ri in createdRequestItems)
                {
                    context.MaterialReservation.Add(new Domain.Entities.Core.MaterialReservation
                    {
                        BranchId = order.BranchId,
                        PlantId = order.PlantId,
                        MaterialRequestItemId = ri.Id,
                        RawMaterialLotId = null,
                        WarehouseId = defaultWarehouseId,
                        ReservedQuantity = 0m,
                        ReservedWeightKg = null,
                        StatusId = pendingResStatusId.Value,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = nowUtc,
                        UpdatedBy = actor,
                        UpdatedOn = nowUtc
                    });
                }

                await context.SaveChangesAsync(cancellationToken);
            }
        }

        return (materialRequest, true);
    }
}
