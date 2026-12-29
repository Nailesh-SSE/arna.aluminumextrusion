using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;

public record GetPendingMaterialAllocationsQuery(int BranchId = 0, int PlantId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<PendingMaterialAllocationDto>>;

public class GetPendingMaterialAllocationsQueryHandler : IRequestHandler<GetPendingMaterialAllocationsQuery, List<PendingMaterialAllocationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPendingMaterialAllocationsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<PendingMaterialAllocationDto>> Handle(GetPendingMaterialAllocationsQuery request, CancellationToken cancellationToken)
    {
        var excludedStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => !s.IsDelete && (s.StatusCode == "CANCELLED" || s.StatusCode == "COMPLETED" || s.StatusCode == "ISSUED"))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var reqQuery = _context.MaterialRequest.AsNoTracking()
            .Where(mr => !mr.IsDelete && mr.IsActive && !excludedStatusIds.Contains(mr.StatusId));

        if (request.BranchId > 0)
            reqQuery = reqQuery.Where(mr => mr.BranchId == request.BranchId);

        if (request.PlantId > 0)
            reqQuery = reqQuery.Where(mr => mr.PlantId == request.PlantId);

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            reqQuery = reqQuery.Where(mr => request.AllowedPlantIds.Contains(mr.PlantId));

        var activeRequests = await reqQuery.ToListAsync(cancellationToken);
        if (!activeRequests.Any())
            return new List<PendingMaterialAllocationDto>();

        var requestIds = activeRequests.Select(r => r.Id).ToList();

        var poIds = activeRequests.Where(r => r.ProductionOrderId.HasValue).Select(r => r.ProductionOrderId!.Value).Distinct().ToList();
        var productionOrders = await _context.ProductionOrder.AsNoTracking()
            .Where(po => poIds.Contains(po.Id))
            .ToDictionaryAsync(po => po.Id, cancellationToken);

        var reqLookup = activeRequests.ToDictionary(r => r.Id, r => new
        {
            r.Id,
            r.RequestNo,
            r.BranchId,
            r.PlantId,
            ProductionOrderId = r.ProductionOrderId,
            ProductionOrderNo = (r.ProductionOrderId.HasValue && productionOrders.TryGetValue(r.ProductionOrderId.Value, out var po)) ? po.ProductionOrderNo : string.Empty
        });

        var items = await _context.MaterialRequestItem.AsNoTracking()
            .Where(mri => requestIds.Contains(mri.MaterialRequestId) && !mri.IsDelete && mri.IsActive)
            .ToListAsync(cancellationToken);

        if (!items.Any())
            return new List<PendingMaterialAllocationDto>();

        var itemIds = items.Select(i => i.Id).ToList();
        var uniqueProductItemIds = items.Select(i => i.ItemId).Distinct().ToList();

        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => uniqueProductItemIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var alloyIds = items.Where(i => i.AlloyId.HasValue).Select(i => i.AlloyId!.Value).Distinct().ToList();
        var alloys = await _context.Alloy.AsNoTracking()
            .Where(a => alloyIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var uomIds = items.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var reservedStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => !s.IsDelete && s.StatusCode == "RESERVED")
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var reservations = await _context.MaterialReservation.AsNoTracking()
            .Where(res => itemIds.Contains(res.MaterialRequestItemId) && !res.IsDelete && res.IsActive && reservedStatusIds.Contains(res.StatusId))
            .Select(res => new { res.MaterialRequestItemId, res.ReservedQuantity })
            .ToListAsync(cancellationToken);

        var reservedSums = reservations
            .GroupBy(x => x.MaterialRequestItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.ReservedQuantity));

        var blockedLotIds = await (from l in _context.RawMaterialLot.AsNoTracking()
                                   join st in _context.StatusMaster.AsNoTracking() on l.StatusId equals st.Id into stJoin
                                   from st in stJoin.DefaultIfEmpty()
                                   where (request.BranchId <= 0 || l.BranchId == request.BranchId)
                                         && (request.PlantId <= 0 || l.PlantId == request.PlantId)
                                         && (l.IsDelete || !l.IsActive || st == null || st.StatusCode != "ACTIVE")
                                   select l.Id)
            .ToListAsync(cancellationToken);

        var stockQuery = _context.StockBalance.AsNoTracking()
            .Where(s => uniqueProductItemIds.Contains(s.ItemId)
                        && !s.IsDelete && s.IsActive
                        && (!s.RawMaterialLotId.HasValue || !blockedLotIds.Contains(s.RawMaterialLotId.Value)));

        if (request.BranchId > 0)
            stockQuery = stockQuery.Where(s => s.BranchId == request.BranchId);

        if (request.PlantId > 0)
            stockQuery = stockQuery.Where(s => s.PlantId == request.PlantId);

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            stockQuery = stockQuery.Where(s => request.AllowedPlantIds.Contains(s.PlantId));

        var stocks = await stockQuery
            .Select(s => new { s.ItemId, Available = s.Quantity - s.ReservedQuantity })
            .ToListAsync(cancellationToken);

        var stockSums = stocks
            .GroupBy(x => x.ItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => Math.Max(0m, x.Available)));

        var result = new List<PendingMaterialAllocationDto>();

        foreach (var item in items)
        {
            decimal requestedQty = item.RequestedQuantity ?? item.RequestedWeight ?? 0m;
            decimal reserved = reservedSums.TryGetValue(item.Id, out var rQty) ? rQty : 0m;
            decimal remaining = Math.Max(0m, requestedQty - reserved);

            if (remaining <= 0)
                continue;

            decimal availStock = stockSums.TryGetValue(item.ItemId, out var aQty) ? aQty : 0m;
            var reqMeta = reqLookup.TryGetValue(item.MaterialRequestId, out var rm) ? rm : null;
            itemMasters.TryGetValue(item.ItemId, out var itm);
            alloys.TryGetValue(item.AlloyId ?? 0, out var al);
            uoms.TryGetValue(item.UomId, out var u);

            result.Add(new PendingMaterialAllocationDto
            {
                MaterialRequestId = item.MaterialRequestId,
                RequestNo = reqMeta?.RequestNo ?? string.Empty,
                MaterialRequestItemId = item.Id,
                LineNo = item.LineNo,
                ProductionOrderId = reqMeta?.ProductionOrderId,
                ProductionOrderNo = reqMeta?.ProductionOrderNo,
                ItemId = item.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                AlloyId = item.AlloyId,
                AlloyCode = al?.AlloyCode ?? string.Empty,
                RequestedQuantity = requestedQty,
                UomId = item.UomId,
                UomCode = u?.UomCode ?? string.Empty,
                RequestedWeight = item.RequestedWeight,
                AlreadyReservedQuantity = reserved,
                RemainingQuantity = remaining,
                AvailableStockQuantity = availStock,
                RequiredByDate = item.RequiredByDate,
                Remarks = item.Remarks
            });
        }

        return result.OrderBy(x => x.RequiredByDate ?? DateTime.MaxValue).ThenBy(x => x.RequestNo).ToList();
    }
}
