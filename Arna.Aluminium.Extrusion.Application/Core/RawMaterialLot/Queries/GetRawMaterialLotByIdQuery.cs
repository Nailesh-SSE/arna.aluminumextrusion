using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.RawMaterialLot.Queries;

public record GetRawMaterialLotByIdQuery(int Id) : IRequest<RawMaterialLotDto?>;

public class GetRawMaterialLotByIdQueryHandler : IRequestHandler<GetRawMaterialLotByIdQuery, RawMaterialLotDto?>
{
    private readonly IApplicationDbContext _context;

    public GetRawMaterialLotByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<RawMaterialLotDto?> Handle(GetRawMaterialLotByIdQuery request, CancellationToken cancellationToken)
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
                    where l.Id == request.Id && !l.IsDelete && l.IsActive
                    select new RawMaterialLotDto
                    {
                        Id = l.Id,
                        BranchId = l.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = l.PlantId,
                        PlantCode = pl != null ? pl.PlantCode : string.Empty,
                        LotNumber = l.LotNumber,
                        GoodsReceiptItemId = l.GoodsReceiptItemId,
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

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}

