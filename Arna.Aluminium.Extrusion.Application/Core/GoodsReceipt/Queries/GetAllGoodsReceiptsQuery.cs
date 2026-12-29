using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Queries;

public record GetAllGoodsReceiptsQuery(int BranchId = 0, int PlantId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<GoodsReceiptDto>>;

public class GetAllGoodsReceiptsQueryHandler : IRequestHandler<GetAllGoodsReceiptsQuery, List<GoodsReceiptDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllGoodsReceiptsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<GoodsReceiptDto>> Handle(GetAllGoodsReceiptsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.GoodsReceipt.AsNoTracking()
            .Where(g => !g.IsDelete && g.IsActive);

        if (request.BranchId > 0)
            query = query.Where(g => g.BranchId == request.BranchId);

        if (request.PlantId > 0)
            query = query.Where(g => g.PlantId == request.PlantId);

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(g => request.AllowedPlantIds.Contains(g.PlantId));

        var receipts = await query
            .OrderByDescending(g => g.Id)
            .ToListAsync(cancellationToken);

        if (!receipts.Any())
            return new List<GoodsReceiptDto>();

        var receiptIds = receipts.Select(r => r.Id).ToList();

        var branchIds = receipts.Select(r => r.BranchId).Distinct().ToList();
        var branches = await _context.Branch.AsNoTracking()
            .Where(c => branchIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var plantIds = receipts.Select(r => r.PlantId).Distinct().ToList();
        var plants = await _context.Plant.AsNoTracking()
            .Where(p => plantIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var supplierIds = receipts.Select(r => r.SupplierId).Distinct().ToList();
        var suppliers = await _context.Supplier.AsNoTracking()
            .Where(s => supplierIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var statusIds = receipts.Select(r => r.StatusId).Distinct().ToList();
        var statuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => statusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var userIds = receipts.Where(r => r.ReceivedByUserId.HasValue).Select(r => r.ReceivedByUserId!.Value).Distinct().ToList();
        var users = await _context.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var itemEntities = await _context.GoodsReceiptItem.AsNoTracking()
            .Where(i => !i.IsDelete && receiptIds.Contains(i.GoodsReceiptId))
            .ToListAsync(cancellationToken);

        var itemProductIds = itemEntities.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemProductIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var uomIds = itemEntities.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var dieIds = itemEntities.Where(i => i.DieId.HasValue).Select(i => i.DieId!.Value).Distinct().ToList();
        var dies = dieIds.Any()
            ? await _context.DieMaster.AsNoTracking().Where(d => dieIds.Contains(d.Id)).ToDictionaryAsync(d => d.Id, cancellationToken)
            : new Dictionary<int, Domain.Entities.Core.DieMaster>();

        var qualityChecks = await (from qc in _context.QualityCheck.AsNoTracking()
                                   join st in _context.StatusMaster.AsNoTracking() on qc.StatusId equals st.Id into stJoin
                                   from st in stJoin.DefaultIfEmpty()
                                   where qc.GoodsReceiptId.HasValue && receiptIds.Contains(qc.GoodsReceiptId.Value) && !qc.IsDelete
                                   select new
                                   {
                                       GoodsReceiptId = qc.GoodsReceiptId!.Value,
                                       qc.Id,
                                       qc.CheckNo,
                                       QaStatusCode = st != null ? st.StatusCode : string.Empty,
                                       QaStatusName = st != null ? st.StatusName : string.Empty
                                   }).ToListAsync(cancellationToken);
        var qcByReceipt = qualityChecks.GroupBy(x => x.GoodsReceiptId).ToDictionary(g => g.Key, g => g.First());

        var itemsByReceipt = itemEntities.Select(i =>
        {
            itemMasters.TryGetValue(i.ItemId, out var itm);
            uoms.TryGetValue(i.UomId, out var uom);
            dies.TryGetValue(i.DieId ?? 0, out var dm);

            var itemDto = new GoodsReceiptItemDto
            {
                Id = i.Id,
                GoodsReceiptId = i.GoodsReceiptId,
                LineNo = i.LineNo,
                ItemId = i.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                ItemType = itm?.ItemType ?? "RAW_MATERIAL",
                DieId = i.DieId,
                DieCode = dm?.DieCode,
                ReceivedQuantity = i.ReceivedQuantity,
                UomId = i.UomId,
                UomCode = uom?.UomCode ?? string.Empty,
                ReceivedWeightKg = i.ReceivedWeightKg,
                HeatNumber = i.HeatNumber,
                IsActive = i.IsActive
            };

            return itemDto;
        }).ToLookup(i => i.GoodsReceiptId);

        var goodsReceiptList = receipts.Select(g =>
        {
            branches.TryGetValue(g.BranchId, out var c);
            plants.TryGetValue(g.PlantId, out var pl);
            suppliers.TryGetValue(g.SupplierId, out var s);
            statuses.TryGetValue(g.StatusId, out var st);
            users.TryGetValue(g.ReceivedByUserId ?? 0, out var u);
            qcByReceipt.TryGetValue(g.Id, out var qcInfo);

            var receiptDto = new GoodsReceiptDto
            {
                Id = g.Id,
                BranchId = g.BranchId,
                BranchName = c?.Name ?? string.Empty,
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
                CreatedOn = g.CreatedOn,
                Items = itemsByReceipt[g.Id].OrderBy(i => i.LineNo).ToList()
            };

            return receiptDto;
        }).ToList();

        return goodsReceiptList;
    }
}
