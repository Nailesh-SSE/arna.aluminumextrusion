using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Queries;

public record GetItemByIdQuery(int Id, int BranchId = 0) : IRequest<ItemMasterDto?>;

public class GetItemByIdQueryHandler : IRequestHandler<GetItemByIdQuery, ItemMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetItemByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ItemMasterDto?> Handle(GetItemByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await (from i in _context.ItemMaster.AsNoTracking()
                          join comp in _context.Branch.AsNoTracking() on i.BranchId equals comp.Id into compGroup
                          from comp in compGroup.DefaultIfEmpty()
                          join u in _context.Uom.AsNoTracking() on i.UomId equals u.Id into uGroup
                          from u in uGroup.DefaultIfEmpty()
                          join cat in _context.Category.AsNoTracking() on i.CategoryId equals cat.Id into catGroup
                          from cat in catGroup.DefaultIfEmpty()
                          where i.Id == request.Id && (request.BranchId <= 0 || i.BranchId == request.BranchId) && !i.IsDelete && i.IsActive
                          select new ItemMasterDto
                          {
                              Id = i.Id,
                              BranchId = i.BranchId,
                              BranchName = comp != null ? comp.Name : string.Empty,
                              ItemCode = i.ItemCode,
                              ItemName = i.ItemName,
                              UomId = i.UomId,
                              UomCode = u != null ? u.UomCode : string.Empty,
                              UomName = u != null ? u.UomName : string.Empty,
                              CategoryId = i.CategoryId,
                              CategoryCode = cat != null ? cat.CategoryCode : null,
                              CategoryName = cat != null ? cat.CategoryName : null,
                              ItemType = i.ItemType,
                              IsLotTracked = i.IsLotTracked,
                              IsActive = i.IsActive,
                              CreatedBy = i.CreatedBy,
                              CreatedOn = i.CreatedOn,
                              UpdatedBy = i.UpdatedBy,
                              UpdatedOn = i.UpdatedOn
                          }).FirstOrDefaultAsync(cancellationToken);

        if (item == null)
            return null;

        var plantMappings = await (from m in _context.ItemPlantMapping.AsNoTracking()
                                   join pl in _context.Plant.AsNoTracking() on m.PlantId equals pl.Id into plGroup
                                   from pl in plGroup.DefaultIfEmpty()
                                   where m.ItemId == item.Id && !m.IsDelete && m.IsActive
                                   select new ItemPlantMappingDto
                                   {
                                       Id = m.Id,
                                       ItemId = m.ItemId,
                                       PlantId = m.PlantId,
                                       PlantCode = pl != null ? pl.PlantCode : string.Empty,
                                       PlantName = pl != null ? pl.PlantName : string.Empty,
                                       IsManufactured = m.IsManufactured,
                                       IsPurchased = m.IsPurchased,
                                       IsStocked = m.IsStocked,
                                       IsActive = m.IsActive
                                   }).ToListAsync(cancellationToken);

        item.PlantMappings = plantMappings;

        if (item.ItemType == "PACKING")
        {
            var packing = await (from p in _context.PackingMaterial.AsNoTracking()
                                 join u in _context.Uom.AsNoTracking() on p.TareWeightUomId equals u.Id into uGroup
                                 from u in uGroup.DefaultIfEmpty()
                                 where p.ItemId == item.Id && !p.IsDelete && p.IsActive
                                 select new PackingMaterialDto
                                 {
                                     Id = p.Id,
                                     ItemId = p.ItemId,
                                     StandardTareWeight = p.StandardTareWeight,
                                     TareWeightUomId = p.TareWeightUomId,
                                     TareWeightUomCode = u != null ? u.UomCode : null,
                                     IsActive = p.IsActive
                                 }).FirstOrDefaultAsync(cancellationToken);

            item.PackingDetails = packing;
        }

        return item;
    }
}
