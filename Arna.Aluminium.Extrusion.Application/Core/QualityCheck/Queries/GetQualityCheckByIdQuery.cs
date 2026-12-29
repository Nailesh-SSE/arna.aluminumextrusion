using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;

public record GetQualityCheckByIdQuery(
    int Id,
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<QualityCheckDto?>;

public class GetQualityCheckByIdQueryHandler : IRequestHandler<GetQualityCheckByIdQuery, QualityCheckDto?>
{
    private readonly IApplicationDbContext _context;

    public GetQualityCheckByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<QualityCheckDto?> Handle(GetQualityCheckByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from qc in _context.QualityCheck.AsNoTracking()
                         join c in _context.Branch.AsNoTracking() on qc.BranchId equals c.Id into cJoin
                         from c in cJoin.DefaultIfEmpty()
                         join p in _context.Plant.AsNoTracking() on qc.PlantId equals p.Id into pJoin
                         from p in pJoin.DefaultIfEmpty()
                         join gr in _context.GoodsReceipt.AsNoTracking() on qc.GoodsReceiptId equals gr.Id into grJoin
                         from gr in grJoin.DefaultIfEmpty()
                         join sup in _context.Supplier.AsNoTracking() on (gr != null ? gr.SupplierId : 0) equals sup.Id into supJoin
                         from sup in supJoin.DefaultIfEmpty()
                         join dp in _context.DiePreparation.AsNoTracking() on qc.DiePreparationId equals dp.Id into dpJoin
                         from dp in dpJoin.DefaultIfEmpty()
                         join u in _context.Users.AsNoTracking() on qc.InspectorUserId equals u.Id into uJoin
                         from u in uJoin.DefaultIfEmpty()
                         join st in _context.StatusMaster.AsNoTracking() on qc.StatusId equals st.Id into stJoin
                         from st in stJoin.DefaultIfEmpty()
                         where qc.Id == request.Id && !qc.IsDelete
                               && (request.BranchId <= 0 || qc.BranchId == request.BranchId)
                               && (request.PlantId <= 0 || qc.PlantId == request.PlantId)
                               && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(qc.PlantId))
                         select new QualityCheckDto
                         {
                             Id = qc.Id,
                             BranchId = qc.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = qc.PlantId,
                             PlantCode = p != null ? p.PlantCode : string.Empty,
                             PlantName = p != null ? p.PlantName : string.Empty,
                             CheckNo = qc.CheckNo,
                             CheckType = qc.CheckType,
                             GoodsReceiptId = qc.GoodsReceiptId,
                             GrnNo = gr != null ? gr.GoodsReceiptNo : null,
                             SupplierId = gr != null ? gr.SupplierId : null,
                             SupplierName = sup != null ? sup.SupplierName : null,
                             DiePreparationId = qc.DiePreparationId,
                             PreparationNo = dp != null ? dp.PreparationNo : null,
                             InspectorUserId = qc.InspectorUserId,
                             InspectorUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : null,
                             CheckDate = qc.CheckDate,
                             InspectedDate = qc.InspectedDate,
                             StatusId = qc.StatusId,
                             StatusCode = st != null ? st.StatusCode : string.Empty,
                             StatusName = st != null ? st.StatusName : string.Empty,
                             IsConditionalApproval = qc.IsConditionalApproval,
                             CertificateNo = qc.CertificateNo,
                             AttachmentData = qc.AttachmentData,
                             Remarks = qc.Remarks,
                             IsActive = qc.IsActive,
                             CreatedOn = qc.CreatedOn,
                             UpdatedOn = qc.UpdatedOn
                         }).FirstOrDefaultAsync(cancellationToken);

        if (dto == null)
            return null;

        dto.Items = await (from qci in _context.QualityCheckItem.AsNoTracking()
                           join gri in _context.GoodsReceiptItem.AsNoTracking() on qci.GoodsReceiptItemId equals gri.Id into griJoin
                           from gri in griJoin.DefaultIfEmpty()
                           join itm in _context.ItemMaster.AsNoTracking() on (gri != null ? gri.ItemId : 0) equals itm.Id into itmJoin
                           from itm in itmJoin.DefaultIfEmpty()
                           join al in _context.Alloy.AsNoTracking() on (gri != null ? gri.AlloyId : null) equals (int?)al.Id into alJoin
                           from al in alJoin.DefaultIfEmpty()
                           join dm in _context.DieMaster.AsNoTracking() on (gri != null ? gri.DieId : null) equals (int?)dm.Id into dmJoin
                           from dm in dmJoin.DefaultIfEmpty()
                           join lot in _context.RawMaterialLot.AsNoTracking() on qci.RawMaterialLotId equals lot.Id into lotJoin
                           from lot in lotJoin.DefaultIfEmpty()
                           join wh in _context.Warehouse.AsNoTracking() on (gri != null ? gri.WarehouseId : null) equals (int?)wh.Id into whJoin
                           from wh in whJoin.DefaultIfEmpty()
                           join loc in _context.WarehouseLocation.AsNoTracking() on (gri != null ? gri.WarehouseLocationId : null) equals (int?)loc.Id into locJoin
                           from loc in locJoin.DefaultIfEmpty()
                           join st in _context.StatusMaster.AsNoTracking() on qci.StatusId equals st.Id into stJoin
                           from st in stJoin.DefaultIfEmpty()
                           join rc in _context.ReasonCode.AsNoTracking() on qci.ReasonCodeId equals rc.Id into rcJoin
                           from rc in rcJoin.DefaultIfEmpty()
                           where qci.QualityCheckId == dto.Id && !qci.IsDelete
                           orderby qci.LineNo
                           select new QualityCheckItemDto
                           {
                               Id = qci.Id,
                               QualityCheckId = qci.QualityCheckId,
                               LineNo = qci.LineNo,
                               GoodsReceiptItemId = qci.GoodsReceiptItemId,
                               RawMaterialLotId = qci.RawMaterialLotId,
                               ItemId = gri != null ? gri.ItemId : null,
                               ItemCode = itm != null ? itm.ItemCode : null,
                               ItemName = itm != null ? itm.ItemName : null,
                               ItemType = itm != null ? itm.ItemType : "RAW_MATERIAL",
                               AlloyId = gri != null ? gri.AlloyId : null,
                               AlloyCode = al != null ? al.AlloyCode : null,
                               HeatNumber = gri != null ? gri.HeatNumber : null,
                               LotNumber = lot != null ? lot.LotNumber : null,
                               DieId = gri != null ? gri.DieId : null,
                               DieCode = dm != null ? dm.DieCode : null,
                               WarehouseId = gri != null ? gri.WarehouseId : null,
                               WarehouseName = wh != null ? wh.WarehouseName : null,
                               WarehouseLocationId = gri != null ? gri.WarehouseLocationId : null,
                               WarehouseLocationCode = loc != null ? loc.LocationCode : null,
                               SampledQuantity = qci.SampledQuantity,
                               AcceptedQuantity = qci.AcceptedQuantity,
                               RejectedQuantity = qci.RejectedQuantity,
                               AcceptedWeightKg = qci.AcceptedWeightKg,
                               RejectedWeightKg = qci.RejectedWeightKg,
                               StatusId = qci.StatusId,
                               StatusCode = st != null ? st.StatusCode : string.Empty,
                               StatusName = st != null ? st.StatusName : string.Empty,
                               ReasonCodeId = qci.ReasonCodeId,
                               ReasonCode = rc != null ? rc.Code : null,
                               ReasonName = rc != null ? rc.ReasonName : null,
                               Disposition = qci.Disposition,
                               IsReleasedToStock = qci.IsReleasedToStock,
                               Remarks = qci.Remarks,
                               IsActive = qci.IsActive
                           }).ToListAsync(cancellationToken);

        var itemIds = dto.Items.Select(i => i.Id).ToList();
        if (itemIds.Count > 0)
        {
            var parameters = await _context.QualityCheckParameter
                .AsNoTracking()
                .Where(p => itemIds.Contains(p.QualityCheckItemId) && !p.IsDelete)
                .OrderBy(p => p.Id)
                .Select(p => new QualityCheckParameterDto
                {
                    Id = p.Id,
                    QualityCheckItemId = p.QualityCheckItemId,
                    ParameterName = p.ParameterName,
                    ExpectedSpec = p.ExpectedSpec,
                    MeasuredValue = p.MeasuredValue,
                    IsPassed = p.IsPassed,
                    Remarks = p.Remarks
                })
                .ToListAsync(cancellationToken);

            var paramsByItem = parameters.GroupBy(p => p.QualityCheckItemId).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var item in dto.Items)
            {
                if (paramsByItem.TryGetValue(item.Id, out var pList))
                    item.Parameters = pList;
            }
        }

        var linkedReturns = await _context.InwardReturn
            .AsNoTracking()
            .Where(r => r.QualityCheckId == dto.Id && !r.IsDelete)
            .Select(r => new { r.Id, r.ReturnNo })
            .ToListAsync(cancellationToken);

        dto.ReturnIds = linkedReturns.Select(r => r.Id).ToList();
        dto.ReturnNos = linkedReturns.Select(r => r.ReturnNo).ToList();

        return dto;
    }
}
