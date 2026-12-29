using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Queries;

public record GetGoodsReceiptByIdQuery(int Id, int BranchId = 0, int PlantId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<GoodsReceiptDto?>;

public class GetGoodsReceiptByIdQueryHandler : IRequestHandler<GetGoodsReceiptByIdQuery, GoodsReceiptDto?>
{
    private readonly IApplicationDbContext _context;

    public GetGoodsReceiptByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<GoodsReceiptDto?> Handle(GetGoodsReceiptByIdQuery request, CancellationToken cancellationToken)
    {
        var g = await _context.GoodsReceipt.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && x.IsActive
                                      && (request.BranchId <= 0 || x.BranchId == request.BranchId)
                                      && (request.PlantId <= 0 || x.PlantId == request.PlantId)
                                      && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(x.PlantId)),
                cancellationToken);

        if (g == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == g.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == g.PlantId, cancellationToken);
        var s = await _context.Supplier.AsNoTracking().FirstOrDefaultAsync(x => x.Id == g.SupplierId, cancellationToken);
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(x => x.Id == g.StatusId, cancellationToken);
        var u = g.ReceivedByUserId.HasValue ? await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == g.ReceivedByUserId.Value, cancellationToken) : null;
        var qcInfo = await (from qc in _context.QualityCheck.AsNoTracking()
                            join qst in _context.StatusMaster.AsNoTracking() on qc.StatusId equals qst.Id into qstJoin
                            from qst in qstJoin.DefaultIfEmpty()
                            where qc.GoodsReceiptId == g.Id && !qc.IsDelete
                            select new { qc.Id, qc.CheckNo, QaStatusCode = qst != null ? qst.StatusCode : string.Empty, QaStatusName = qst != null ? qst.StatusName : string.Empty })
            .FirstOrDefaultAsync(cancellationToken);

        var receipt = new GoodsReceiptDto
        {
            Id = g.Id,
            BranchId = g.BranchId,
            BranchName = comp?.Name ?? string.Empty,
            PlantId = g.PlantId,
            PlantCode = pl?.PlantCode ?? string.Empty,
            PlantName = pl?.PlantName ?? string.Empty,
            GoodsReceiptNo = g.GoodsReceiptNo,
            SupplierId = g.SupplierId,
            SupplierName = s?.SupplierName ?? string.Empty,
            ReceiptDateTime = g.ReceiptDateTime,
            PackingSlipNo = g.PackingSlipNo,
            VehicleNumber = g.VehicleNumber,
            StatusId = g.StatusId,
            StatusCode = st?.StatusCode ?? string.Empty,
            StatusName = st?.StatusName ?? string.Empty,
            ReceivedByUserId = g.ReceivedByUserId,
            ReceivedByUserName = u?.UserName ?? string.Empty,
            QualityCheckId = qcInfo?.Id,
            CheckNo = qcInfo?.CheckNo,
            QaStatusCode = qcInfo?.QaStatusCode,
            QaStatusName = qcInfo?.QaStatusName,
            Remarks = g.Remarks,
            IsActive = g.IsActive,
            CreatedOn = g.CreatedOn
        };

        var items = await _context.GoodsReceiptItem.AsNoTracking()
            .Where(i => i.GoodsReceiptId == receipt.Id && !i.IsDelete && i.IsActive)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
            return receipt;

        var itemProductIds = items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemProductIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var alloyIds = items.Where(i => i.AlloyId.HasValue).Select(i => i.AlloyId!.Value).Distinct().ToList();
        var alloys = await _context.Alloy.AsNoTracking()
            .Where(a => alloyIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var uomIds = items.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var warehouseIds = items.Where(i => i.WarehouseId.HasValue).Select(i => i.WarehouseId!.Value).Distinct().ToList();
        var warehouses = await _context.Warehouse.AsNoTracking()
            .Where(w => warehouseIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, cancellationToken);

        var locIds = items.Where(i => i.WarehouseLocationId.HasValue).Select(i => i.WarehouseLocationId!.Value).Distinct().ToList();
        var locations = await _context.WarehouseLocation.AsNoTracking()
            .Where(l => locIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, cancellationToken);

        var dieIds = items.Where(i => i.DieId.HasValue).Select(i => i.DieId!.Value).Distinct().ToList();
        var dies = dieIds.Any()
            ? await _context.DieMaster.AsNoTracking().Where(d => dieIds.Contains(d.Id)).ToDictionaryAsync(d => d.Id, cancellationToken)
            : new System.Collections.Generic.Dictionary<int, Domain.Entities.Core.DieMaster>();

        receipt.Items = items.Select(i =>
        {
            itemMasters.TryGetValue(i.ItemId, out var itm);
            alloys.TryGetValue(i.AlloyId ?? 0, out var a);
            uoms.TryGetValue(i.UomId, out var uom);
            warehouses.TryGetValue(i.WarehouseId ?? 0, out var w);
            locations.TryGetValue(i.WarehouseLocationId ?? 0, out var loc);
            dies.TryGetValue(i.DieId ?? 0, out var dm);

            return new GoodsReceiptItemDto
            {
                Id = i.Id,
                GoodsReceiptId = i.GoodsReceiptId,
                LineNo = i.LineNo,
                ItemId = i.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                ItemType = itm?.ItemType ?? "RAW_MATERIAL",
                AlloyId = i.AlloyId,
                AlloyCode = a?.AlloyCode ?? string.Empty,
                DieId = i.DieId,
                DieCode = dm?.DieCode,
                ReceivedQuantity = i.ReceivedQuantity,
                UomId = i.UomId,
                UomCode = uom?.UomCode ?? string.Empty,
                ReceivedWeightKg = i.ReceivedWeightKg,
                HeatNumber = i.HeatNumber,
                DiameterMm = i.DiameterMm,
                LengthMm = i.LengthMm,
                WarehouseId = i.WarehouseId,
                WarehouseName = w?.WarehouseName ?? string.Empty,
                WarehouseLocationId = i.WarehouseLocationId,
                WarehouseLocationCode = loc?.LocationCode ?? string.Empty,
                Remarks = i.Remarks,
                IsActive = i.IsActive,
                CreatedOn = i.CreatedOn
            };
        }).ToList();

        return receipt;
    }
}
