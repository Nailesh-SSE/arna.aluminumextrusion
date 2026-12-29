using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;

public record GetAllQualityChecksQuery(
    int BranchId = 0,
    int PlantId = 0,
    string? CheckType = null,
    string? StatusCode = null,
    IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<QualityCheckDto>>;

public class GetAllQualityChecksQueryHandler : IRequestHandler<GetAllQualityChecksQuery, List<QualityCheckDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllQualityChecksQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<QualityCheckDto>> Handle(GetAllQualityChecksQuery request, CancellationToken cancellationToken)
    {
        var query = from qc in _context.QualityCheck.AsNoTracking()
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
                    where !qc.IsDelete
                          && qc.CheckType != "PRODUCTION_QA"
                          && (request.BranchId <= 0 || qc.BranchId == request.BranchId)
                          && (request.PlantId <= 0 || qc.PlantId == request.PlantId)
                          && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(qc.PlantId))
                          && (string.IsNullOrWhiteSpace(request.CheckType) || qc.CheckType == request.CheckType)
                          && (string.IsNullOrWhiteSpace(request.StatusCode) || (st != null && st.StatusCode == request.StatusCode))
                    orderby qc.CheckDate descending, qc.Id descending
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
                        Remarks = qc.Remarks,
                        IsActive = qc.IsActive,
                        CreatedOn = qc.CreatedOn,
                        UpdatedOn = qc.UpdatedOn
                    };

        var list = await query.ToListAsync(cancellationToken);
        if (list.Count == 0)
            return list;

        var qcIds = list.Select(x => x.Id).ToList();

        var itemSummaries = await (from qci in _context.QualityCheckItem.AsNoTracking()
                                   join st in _context.StatusMaster.AsNoTracking() on qci.StatusId equals st.Id into stJoin
                                   from st in stJoin.DefaultIfEmpty()
                                   join gri in _context.GoodsReceiptItem.AsNoTracking() on qci.GoodsReceiptItemId equals gri.Id into griJoin
                                   from gri in griJoin.DefaultIfEmpty()
                                   join itm in _context.ItemMaster.AsNoTracking() on (gri != null ? gri.ItemId : 0) equals itm.Id into itmJoin
                                   from itm in itmJoin.DefaultIfEmpty()
                                   where qcIds.Contains(qci.QualityCheckId) && !qci.IsDelete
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
                                       SampledQuantity = qci.SampledQuantity,
                                       AcceptedQuantity = qci.AcceptedQuantity,
                                       RejectedQuantity = qci.RejectedQuantity,
                                       AcceptedWeightKg = qci.AcceptedWeightKg,
                                       RejectedWeightKg = qci.RejectedWeightKg,
                                       StatusId = qci.StatusId,
                                       StatusCode = st != null ? st.StatusCode : string.Empty,
                                       StatusName = st != null ? st.StatusName : string.Empty,
                                       Disposition = qci.Disposition,
                                       IsReleasedToStock = qci.IsReleasedToStock,
                                       IsActive = qci.IsActive
                                   }).ToListAsync(cancellationToken);

        var itemsByQc = itemSummaries.GroupBy(i => i.QualityCheckId).ToDictionary(g => g.Key, g => g.ToList());

        var returns = await _context.InwardReturn.AsNoTracking()
            .Where(r => r.QualityCheckId.HasValue && qcIds.Contains(r.QualityCheckId.Value) && !r.IsDelete)
            .Select(r => new { r.Id, QualityCheckId = r.QualityCheckId!.Value, r.ReturnNo })
            .ToListAsync(cancellationToken);
        var returnsByQc = returns.GroupBy(r => r.QualityCheckId).ToDictionary(g => g.Key, g => g.ToList());

        foreach (var qc in list)
        {
            if (itemsByQc.TryGetValue(qc.Id, out var qItems))
                qc.Items = qItems;
            if (returnsByQc.TryGetValue(qc.Id, out var qReturns))
            {
                qc.ReturnIds = qReturns.Select(r => r.Id).ToList();
                qc.ReturnNos = qReturns.Select(r => r.ReturnNo).ToList();
            }
        }

        return list;
    }
}
