using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Queries;

public record GetAllProductionBatchesQuery(int BranchId = 0, int PlantId = 0, List<int>? AllowedPlantIds = null) : IRequest<List<ProductionBatchDto>>;

public class GetAllProductionBatchesQueryHandler : IRequestHandler<GetAllProductionBatchesQuery, List<ProductionBatchDto>>
{
    private readonly IApplicationDbContext _context;
    public GetAllProductionBatchesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProductionBatchDto>> Handle(GetAllProductionBatchesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ProductionBatch.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));

        return await (from e in query
                      join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                      join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                      join poi in _context.ProductionOrderItem.AsNoTracking() on e.ProductionOrderItemId equals poi.Id into poij from poi in poij.DefaultIfEmpty()
                      join po in _context.ProductionOrder.AsNoTracking() on poi.ProductionOrderId equals po.Id into poj from po in poj.DefaultIfEmpty()
                      join prf in _context.ProfileMaster.AsNoTracking() on e.ProfileId equals prf.Id into prfj from prf in prfj.DefaultIfEmpty()
                      join al in _context.Alloy.AsNoTracking() on e.AlloyId equals al.Id into alj from al in alj.DefaultIfEmpty()
                      join tp in _context.Temper.AsNoTracking() on e.TargetTemperId equals tp.Id into tpj from tp in tpj.DefaultIfEmpty()
                      join uom in _context.Uom.AsNoTracking() on e.UomId equals uom.Id into uomj from uom in uomj.DefaultIfEmpty()
                      join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                      join itm in _context.ItemMaster.AsNoTracking() on e.ItemId equals itm.Id into itmj from itm in itmj.DefaultIfEmpty()
                      orderby e.CreatedOn descending
                      select new ProductionBatchDto
                      {
                          Id = e.Id,
                          BranchId = e.BranchId,
                          BranchName = c != null ? c.Name : string.Empty,
                          PlantId = e.PlantId,
                          PlantName = p != null ? p.PlantName : string.Empty,
                          ProductionOrderItemId = e.ProductionOrderItemId,
                          ProductionOrderId = po != null ? po.Id : 0,
                          ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                          LineNo = poi != null ? poi.LineNo : 0,
                          BatchNo = e.BatchNo,
                          ProfileId = e.ProfileId,
                          ProfileCode = prf != null ? prf.ProfileCode : null,
                          ProfileName = prf != null ? prf.ProfileName : null,
                          AlloyId = e.AlloyId,
                          AlloyCode = al != null ? al.AlloyCode : null,
                          TargetTemperId = e.TargetTemperId,
                          TemperCode = tp != null ? tp.TemperCode : null,
                          Quantity = e.Quantity,
                          UomId = e.UomId,
                          UomCode = uom != null ? uom.UomCode : string.Empty,
                          Weight = e.Weight,
                          StatusId = e.StatusId,
                          StatusCode = s != null ? s.StatusCode : string.Empty,
                          StatusName = s != null ? s.StatusName : string.Empty,
                          ItemId = e.ItemId,
                          ItemCode = itm != null ? itm.ItemCode : string.Empty,
                          ItemName = itm != null ? itm.ItemName : string.Empty,
                          RequiredLengthMm = e.RequiredLengthMm,
                          IsActive = e.IsActive,
                          CreatedOn = e.CreatedOn,
                          UpdatedOn = e.UpdatedOn
                      }).ToListAsync(cancellationToken);
    }
}
