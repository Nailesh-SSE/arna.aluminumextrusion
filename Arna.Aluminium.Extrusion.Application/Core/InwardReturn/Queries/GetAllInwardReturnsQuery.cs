using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Queries;

public record GetAllInwardReturnsQuery(
    int BranchId = 0,
    int PlantId = 0,
    string? ReturnType = null,
    string? StatusCode = null,
    IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<InwardReturnDto>>;

public class GetAllInwardReturnsQueryHandler : IRequestHandler<GetAllInwardReturnsQuery, List<InwardReturnDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllInwardReturnsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<InwardReturnDto>> Handle(GetAllInwardReturnsQuery request, CancellationToken cancellationToken)
    {
        var query = from r in _context.InwardReturn.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into cJoin
                    from c in cJoin.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on r.PlantId equals p.Id into pJoin
                    from p in pJoin.DefaultIfEmpty()
                    join qc in _context.QualityCheck.AsNoTracking() on r.QualityCheckId equals qc.Id into qcJoin
                    from qc in qcJoin.DefaultIfEmpty()
                    join gr in _context.GoodsReceipt.AsNoTracking() on (qc != null ? qc.GoodsReceiptId : null) equals (int?)gr.Id into grJoin
                    from gr in grJoin.DefaultIfEmpty()
                    join sup in _context.Supplier.AsNoTracking() on r.SupplierId equals sup.Id into supJoin
                    from sup in supJoin.DefaultIfEmpty()
                    join st in _context.StatusMaster.AsNoTracking() on r.StatusId equals st.Id into stJoin
                    from st in stJoin.DefaultIfEmpty()
                    join u in _context.Users.AsNoTracking() on r.ApprovedByUserId equals u.Id into uJoin
                    from u in uJoin.DefaultIfEmpty()
                    where !r.IsDelete
                          && (request.BranchId <= 0 || r.BranchId == request.BranchId)
                          && (request.PlantId <= 0 || r.PlantId == request.PlantId)
                          && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(r.PlantId))
                          && (string.IsNullOrWhiteSpace(request.ReturnType) || r.ReturnType == request.ReturnType)
                          && (string.IsNullOrWhiteSpace(request.StatusCode) || (st != null && st.StatusCode == request.StatusCode))
                    orderby r.ReturnDate descending, r.Id descending
                    select new InwardReturnDto
                    {
                        Id = r.Id,
                        BranchId = r.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = r.PlantId,
                        PlantCode = p != null ? p.PlantCode : string.Empty,
                        PlantName = p != null ? p.PlantName : string.Empty,
                        ReturnNo = r.ReturnNo,
                        ReturnType = r.ReturnType,
                        QualityCheckId = r.QualityCheckId,
                        CheckNo = qc != null ? qc.CheckNo : null,
                        GoodsReceiptId = qc != null ? qc.GoodsReceiptId : null,
                        GrnNo = gr != null ? gr.GoodsReceiptNo : null,
                        SupplierId = r.SupplierId,
                        SupplierCode = sup != null ? sup.SupplierCode : string.Empty,
                        SupplierName = sup != null ? sup.SupplierName : string.Empty,
                        ReturnDate = r.ReturnDate,
                        DispatchedDate = r.DispatchedDate,
                        VehicleNumber = r.VehicleNumber,
                        GatePassNo = r.GatePassNo,
                        StatusId = r.StatusId,
                        StatusCode = st != null ? st.StatusCode : string.Empty,
                        StatusName = st != null ? st.StatusName : string.Empty,
                        ApprovedByUserId = r.ApprovedByUserId,
                        ApprovedByUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : null,
                        Remarks = r.Remarks,
                        IsActive = r.IsActive,
                        CreatedOn = r.CreatedOn,
                        UpdatedOn = r.UpdatedOn
                    };

        var list = await query.ToListAsync(cancellationToken);
        if (list.Count == 0)
            return list;

        var returnIds = list.Select(r => r.Id).ToList();
        var items = await (from ri in _context.InwardReturnItem.AsNoTracking()
                           join qci in _context.QualityCheckItem.AsNoTracking() on ri.QualityCheckItemId equals qci.Id into qciJoin
                           from qci in qciJoin.DefaultIfEmpty()
                           join gri in _context.GoodsReceiptItem.AsNoTracking() on (qci != null ? qci.GoodsReceiptItemId : null) equals (int?)gri.Id into griJoin
                           from gri in griJoin.DefaultIfEmpty()
                           join itm in _context.ItemMaster.AsNoTracking() on (gri != null ? gri.ItemId : 0) equals itm.Id into itmJoin
                           from itm in itmJoin.DefaultIfEmpty()
                           join lot in _context.RawMaterialLot.AsNoTracking() on ri.RawMaterialLotId equals lot.Id into lotJoin
                           from lot in lotJoin.DefaultIfEmpty()
                           join dm in _context.DieMaster.AsNoTracking() on (gri != null ? gri.DieId : null) equals (int?)dm.Id into dmJoin
                           from dm in dmJoin.DefaultIfEmpty()
                           join rc in _context.ReasonCode.AsNoTracking() on ri.ReasonCodeId equals rc.Id into rcJoin
                           from rc in rcJoin.DefaultIfEmpty()
                           where returnIds.Contains(ri.InwardReturnId) && !ri.IsDelete
                           orderby ri.LineNo
                           select new InwardReturnItemDto
                           {
                               Id = ri.Id,
                               InwardReturnId = ri.InwardReturnId,
                               LineNo = ri.LineNo,
                               QualityCheckItemId = ri.QualityCheckItemId,
                               RawMaterialLotId = ri.RawMaterialLotId,
                               LotNumber = lot != null ? lot.LotNumber : null,
                               HeatNumber = lot != null ? lot.HeatNumber : (gri != null ? gri.HeatNumber : null),
                               ItemId = gri != null ? gri.ItemId : (lot != null ? lot.ItemId : null),
                               ItemCode = itm != null ? itm.ItemCode : null,
                               ItemName = itm != null ? itm.ItemName : null,
                               DieId = gri != null ? gri.DieId : null,
                               DieCode = dm != null ? dm.DieCode : null,
                               ReturnQuantity = ri.ReturnQuantity,
                               ReturnWeightKg = ri.ReturnWeightKg,
                               ReasonCodeId = ri.ReasonCodeId,
                               ReasonCode = rc != null ? rc.Code : null,
                               ReasonName = rc != null ? rc.ReasonName : null,
                               Remarks = ri.Remarks,
                               IsActive = ri.IsActive
                           }).ToListAsync(cancellationToken);

        var itemsByReturn = items.GroupBy(i => i.InwardReturnId).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var ret in list)
        {
            if (itemsByReturn.TryGetValue(ret.Id, out var rItems))
                ret.Items = rItems;
        }

        return list;
    }
}
