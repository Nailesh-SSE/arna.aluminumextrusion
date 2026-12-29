using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.StockBalance.Queries;

public record GetStockBalancesQuery(int BranchId = 0, int PlantId = 0, int WarehouseId = 0, int ItemId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<StockBalanceDto>>;

public class GetStockBalancesQueryHandler : IRequestHandler<GetStockBalancesQuery, List<StockBalanceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetStockBalancesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<StockBalanceDto>> Handle(GetStockBalancesQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.StockBalance.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into cGroup
                    from c in cGroup.DefaultIfEmpty()
                    join pl in _context.Plant.AsNoTracking() on s.PlantId equals pl.Id into plGroup
                    from pl in plGroup.DefaultIfEmpty()
                    join w in _context.Warehouse.AsNoTracking() on s.WarehouseId equals w.Id into wGroup
                    from w in wGroup.DefaultIfEmpty()
                    join loc in _context.WarehouseLocation.AsNoTracking() on s.WarehouseLocationId equals loc.Id into locGroup
                    from loc in locGroup.DefaultIfEmpty()
                    join itm in _context.ItemMaster.AsNoTracking() on s.ItemId equals itm.Id into itmGroup
                    from itm in itmGroup.DefaultIfEmpty()
                    join lot in _context.RawMaterialLot.AsNoTracking() on s.RawMaterialLotId equals lot.Id into lotGroup
                    from lot in lotGroup.DefaultIfEmpty()
                    join lotSt in _context.StatusMaster.AsNoTracking() on (lot != null ? lot.StatusId : 0) equals lotSt.Id into lotStGroup
                    from lotSt in lotStGroup.DefaultIfEmpty()
                    join uom in _context.Uom.AsNoTracking() on s.UomId equals uom.Id into uomGroup
                    from uom in uomGroup.DefaultIfEmpty()
                    where !s.IsDelete && s.IsActive
                          && (request.BranchId <= 0 || s.BranchId == request.BranchId)
                          && (request.PlantId <= 0 || s.PlantId == request.PlantId)
                          && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(s.PlantId))
                          && (request.WarehouseId <= 0 || s.WarehouseId == request.WarehouseId)
                          && (request.ItemId <= 0 || s.ItemId == request.ItemId)
                    orderby s.Id descending
                    select new StockBalanceDto
                    {
                        Id = s.Id,
                        BranchId = s.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = s.PlantId,
                        PlantCode = pl != null ? pl.PlantCode : string.Empty,
                        WarehouseId = s.WarehouseId,
                        WarehouseName = w != null ? w.WarehouseName : string.Empty,
                        WarehouseLocationId = s.WarehouseLocationId,
                        WarehouseLocationCode = loc != null ? loc.LocationCode : string.Empty,
                        ItemId = s.ItemId,
                        ItemCode = itm != null ? itm.ItemCode : string.Empty,
                        ItemName = itm != null ? itm.ItemName : string.Empty,
                        RawMaterialLotId = s.RawMaterialLotId,
                        LotNumber = lot != null ? lot.LotNumber : string.Empty,
                        HeatNumber = lot != null ? lot.HeatNumber : string.Empty,
                        LotStatusCode = lotSt != null ? lotSt.StatusCode : string.Empty,
                        LotStatusName = lotSt != null ? lotSt.StatusName : string.Empty,
                        Quantity = s.Quantity,
                        WeightKg = s.WeightKg,
                        ReservedQuantity = s.ReservedQuantity,
                        ReservedWeightKg = s.ReservedWeightKg,
                        UomId = s.UomId,
                        UomCode = uom != null ? uom.UomCode : string.Empty,
                        LastMovementDate = s.LastMovementDate,
                        IsActive = s.IsActive
                    };

        return await query.ToListAsync(cancellationToken);
    }
}

