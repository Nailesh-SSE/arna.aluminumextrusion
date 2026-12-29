using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.RawMaterialLot.Queries;

public record GetAllRawMaterialLotsQuery(int BranchId = 0, int PlantId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<RawMaterialLotDto>>;

public class GetAllRawMaterialLotsQueryHandler : IRequestHandler<GetAllRawMaterialLotsQuery, List<RawMaterialLotDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRawMaterialLotsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<RawMaterialLotDto>> Handle(GetAllRawMaterialLotsQuery request, CancellationToken cancellationToken)
    {
        var query = from l in _context.RawMaterialLot.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on l.BranchId equals c.Id into cGroup
                    from c in cGroup.DefaultIfEmpty()
                    join pl in _context.Plant.AsNoTracking() on l.PlantId equals pl.Id into plGroup
                    from pl in plGroup.DefaultIfEmpty()
                    join itm in _context.ItemMaster.AsNoTracking() on l.ItemId equals itm.Id into itmGroup
                    from itm in itmGroup.DefaultIfEmpty()
                    join a in _context.Alloy.AsNoTracking() on l.AlloyId equals a.Id into aGroup
                    from a in aGroup.DefaultIfEmpty()
                    join s in _context.Supplier.AsNoTracking() on l.SupplierId equals s.Id into sGroup
                    from s in sGroup.DefaultIfEmpty()
                    join st in _context.StatusMaster.AsNoTracking() on l.StatusId equals st.Id into stGroup
                    from st in stGroup.DefaultIfEmpty()
                    join qci in _context.QualityCheckItem.AsNoTracking().Where(x => !x.IsDelete) on l.Id equals qci.RawMaterialLotId into qciGroup
                    from qci in qciGroup.DefaultIfEmpty()
                    join qc in _context.QualityCheck.AsNoTracking().Where(x => !x.IsDelete) on (qci != null ? qci.QualityCheckId : 0) equals qc.Id into qcGroup
                    from qc in qcGroup.DefaultIfEmpty()
                    where !l.IsDelete && l.IsActive
                          && (request.BranchId <= 0 || l.BranchId == request.BranchId)
                          && (request.PlantId <= 0 || l.PlantId == request.PlantId)
                          && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(l.PlantId))
                    orderby l.Id descending
                    select new RawMaterialLotDto
                    {
                        Id = l.Id,
                        BranchId = l.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = l.PlantId,
                        PlantCode = pl != null ? pl.PlantCode : string.Empty,
                        LotNumber = l.LotNumber,
                        GoodsReceiptItemId = l.GoodsReceiptItemId,
                        QualityCheckId = qc != null ? qc.Id : null,
                        CheckNo = qc != null ? qc.CheckNo : null,
                        ItemId = l.ItemId,
                        ItemCode = itm != null ? itm.ItemCode : string.Empty,
                        ItemName = itm != null ? itm.ItemName : string.Empty,
                        AlloyId = l.AlloyId,
                        AlloyCode = a != null ? a.AlloyCode : string.Empty,
                        HeatNumber = l.HeatNumber,
                        SourceType = l.SourceType,
                        SupplierId = l.SupplierId,
                        SupplierName = s != null ? s.SupplierName : string.Empty,
                        DiameterMm = l.DiameterMm,
                        CutLengthMm = l.CutLengthMm,
                        ReceivedPieces = l.ReceivedPieces,
                        CurrentPieces = l.CurrentPieces,
                        ReceivedWeightKg = l.ReceivedWeightKg,
                        CurrentWeightKg = l.CurrentWeightKg,
                        StatusId = l.StatusId,
                        StatusCode = st != null ? st.StatusCode : string.Empty,
                        StatusName = st != null ? st.StatusName : string.Empty,
                        Remarks = l.Remarks,
                        IsActive = l.IsActive,
                        CreatedOn = l.CreatedOn
                    };

        return await query.ToListAsync(cancellationToken);
    }
}

