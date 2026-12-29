using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;

public record CheckProductionOrderStockAvailabilityQuery(int Id) : IRequest<Result<ProductionOrderStockAvailabilityDto>>;

public class CheckProductionOrderStockAvailabilityQueryHandler : IRequestHandler<CheckProductionOrderStockAvailabilityQuery, Result<ProductionOrderStockAvailabilityDto>>
{
    private readonly IApplicationDbContext _context;

    public CheckProductionOrderStockAvailabilityQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<ProductionOrderStockAvailabilityDto>> Handle(CheckProductionOrderStockAvailabilityQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrder.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDelete, cancellationToken);

        if (order == null)
            return Result<ProductionOrderStockAvailabilityDto>.Failure("Production order not found.");

        var poItems = await _context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete && i.IsActive)
            .ToListAsync(cancellationToken);

        var dto = new ProductionOrderStockAvailabilityDto
        {
            ProductionOrderId = order.Id,
            ProductionOrderNo = order.ProductionOrderNo
        };

        if (!poItems.Any())
        {
            dto.IsSufficient = true;
            return Result<ProductionOrderStockAvailabilityDto>.Success(dto);
        }

        var aggregatedRequirements = new Dictionary<int, decimal>();

        var itemIdsNeedingDefaultBom = poItems
            .Where(i => !i.BOMId.HasValue || i.BOMId.Value <= 0)
            .Select(i => i.ItemId)
            .Distinct()
            .ToList();

        var defaultBomsByParent = itemIdsNeedingDefaultBom.Count > 0
            ? await _context.BillOfMaterial.AsNoTracking()
                .Where(b => itemIdsNeedingDefaultBom.Contains(b.ParentItemId) && b.IsDefault && !b.IsDelete && b.IsActive)
                .GroupBy(b => b.ParentItemId)
                .Select(g => new { ParentItemId = g.Key, BomId = g.Select(x => x.Id).FirstOrDefault() })
                .ToDictionaryAsync(x => x.ParentItemId, x => x.BomId, cancellationToken)
            : new Dictionary<int, int>();

        var resolvedBomIds = poItems
            .Select(i => i.BOMId.HasValue && i.BOMId.Value > 0
                ? i.BOMId.Value
                : (defaultBomsByParent.TryGetValue(i.ItemId, out var dBom) ? dBom : 0))
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        var bomComponentsByBomId = resolvedBomIds.Count > 0
            ? (await _context.BillOfMaterialItem.AsNoTracking()
                .Where(b => resolvedBomIds.Contains(b.BillOfMaterialId) && !b.IsDelete && b.IsActive)
                .ToListAsync(cancellationToken))
                .GroupBy(b => b.BillOfMaterialId)
                .ToDictionary(g => g.Key, g => g.ToList())
            : new Dictionary<int, List<Domain.Entities.Core.BillOfMaterialItem>>();

        foreach (var poItem in poItems)
        {
            bool bomExploded = false;
            int? bomId = poItem.BOMId;

            if (!bomId.HasValue || bomId.Value <= 0)
            {
                if (defaultBomsByParent.TryGetValue(poItem.ItemId, out var dBom) && dBom > 0)
                    bomId = dBom;
            }

            if (bomId.HasValue && bomId.Value > 0 && bomComponentsByBomId.TryGetValue(bomId.Value, out var bomComponents) && bomComponents.Count > 0)
            {
                foreach (var bComp in bomComponents)
                {
                    decimal baseWeight = poItem.PlannedQuantity * bComp.QuantityPerBase;
                    decimal scrapMultiplier = 1m + (bComp.ScrapPercent / 100m);
                    decimal totalWeight = Math.Round(baseWeight * scrapMultiplier, 2);

                    int componentId = bComp.ComponentItemId;
                    aggregatedRequirements[componentId] = aggregatedRequirements.TryGetValue(componentId, out var existing)
                        ? existing + totalWeight
                        : totalWeight;
                }
                bomExploded = true;
            }

            if (!bomExploded)
            {
                int directItemId = poItem.ItemId;
                decimal directQty = poItem.PlannedQuantity;
                aggregatedRequirements[directItemId] = aggregatedRequirements.TryGetValue(directItemId, out var existing)
                    ? existing + directQty
                    : directQty;
            }
        }

        var blockedLotIds = await (from l in _context.RawMaterialLot.AsNoTracking()
                                   join st in _context.StatusMaster.AsNoTracking() on l.StatusId equals st.Id into stJoin
                                   from st in stJoin.DefaultIfEmpty()
                                   where l.BranchId == order.BranchId
                                         && l.PlantId == order.PlantId
                                         && (l.IsDelete || !l.IsActive || st == null || st.StatusCode != "ACTIVE")
                                   select l.Id)
            .ToListAsync(cancellationToken);

        var requiredItemIds = aggregatedRequirements.Keys.ToList();
        var itemMap = requiredItemIds.Count > 0
            ? await _context.ItemMaster.AsNoTracking()
                .Where(i => requiredItemIds.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, i => (i.ItemCode, i.ItemName), cancellationToken)
            : new Dictionary<int, (string ItemCode, string ItemName)>();

        var availableByItem = requiredItemIds.Count > 0
            ? await _context.StockBalance.AsNoTracking()
                .Where(s => s.BranchId == order.BranchId &&
                            s.PlantId == order.PlantId &&
                            requiredItemIds.Contains(s.ItemId) &&
                            !s.IsDelete && s.IsActive &&
                            (!s.RawMaterialLotId.HasValue || !blockedLotIds.Contains(s.RawMaterialLotId.Value)))
                .GroupBy(s => s.ItemId)
                .Select(g => new { ItemId = g.Key, Available = g.Sum(s => s.Quantity - s.ReservedQuantity) })
                .ToDictionaryAsync(x => x.ItemId, x => x.Available, cancellationToken)
            : new Dictionary<int, decimal>();

        foreach (var kvp in aggregatedRequirements)
        {
            int rawItemId = kvp.Key;
            decimal requiredQty = kvp.Value;

            bool hasItem = itemMap.TryGetValue(rawItemId, out var item);
            availableByItem.TryGetValue(rawItemId, out var availableStock);

            decimal cleanAvailable = Math.Max(0m, availableStock);
            decimal shortage = Math.Max(0m, requiredQty - cleanAvailable);

            dto.Items.Add(new ProductionOrderItemStockCheckDto
            {
                ItemId = rawItemId,
                ItemCode = hasItem ? item.ItemCode : string.Empty,
                ItemName = hasItem ? item.ItemName : $"Item #{rawItemId}",
                RequiredQuantity = requiredQty,
                AvailableQuantity = cleanAvailable,
                ShortageQuantity = shortage
            });
        }

        dto.TotalRequiredQuantity = dto.Items.Sum(x => x.RequiredQuantity);
        dto.TotalAvailableQuantity = dto.Items.Sum(x => x.AvailableQuantity);
        dto.TotalShortageQuantity = dto.Items.Sum(x => x.ShortageQuantity);
        dto.IsSufficient = dto.TotalShortageQuantity <= 0;

        return Result<ProductionOrderStockAvailabilityDto>.Success(dto);
    }
}
