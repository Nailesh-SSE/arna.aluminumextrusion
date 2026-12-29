using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Queries;

public record GetAllItemsQuery(int BranchId = 0, string? ItemType = null) : IRequest<List<ItemMasterDto>>;

public class GetAllItemsQueryHandler : IRequestHandler<GetAllItemsQuery, List<ItemMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllItemsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ItemMasterDto>> Handle(GetAllItemsQuery request, CancellationToken cancellationToken)
    {
        var query = from i in _context.ItemMaster.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on i.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    join u in _context.Uom.AsNoTracking() on i.UomId equals u.Id into uGroup
                    from u in uGroup.DefaultIfEmpty()
                    join cat in _context.Category.AsNoTracking() on i.CategoryId equals cat.Id into catGroup
                    from cat in catGroup.DefaultIfEmpty()
                    where !i.IsDelete && i.IsActive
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
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(i => i.BranchId == request.BranchId);
        }

        if (!string.IsNullOrWhiteSpace(request.ItemType))
        {
            var normalizedType = request.ItemType.Trim().ToUpper();
            query = query.Where(i => i.ItemType == normalizedType);
        }

        var items = await query.OrderBy(i => i.ItemCode).ToListAsync(cancellationToken);
        if (!items.Any())
            return items;

        var itemIds = items.Select(i => i.Id).ToList();

        var plantMappings = await (from m in _context.ItemPlantMapping.AsNoTracking()
                                   join pl in _context.Plant.AsNoTracking() on m.PlantId equals pl.Id into plGroup
                                   from pl in plGroup.DefaultIfEmpty()
                                   where itemIds.Contains(m.ItemId) && !m.IsDelete && m.IsActive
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

        var mappingsByItem = plantMappings.GroupBy(m => m.ItemId).ToDictionary(g => g.Key, g => g.ToList());

        var packingDetails = await (from p in _context.PackingMaterial.AsNoTracking()
                                    join u in _context.Uom.AsNoTracking() on p.TareWeightUomId equals u.Id into uGroup
                                    from u in uGroup.DefaultIfEmpty()
                                    where itemIds.Contains(p.ItemId) && !p.IsDelete && p.IsActive
                                    select new PackingMaterialDto
                                    {
                                        Id = p.Id,
                                        ItemId = p.ItemId,
                                        StandardTareWeight = p.StandardTareWeight,
                                        TareWeightUomId = p.TareWeightUomId,
                                        TareWeightUomCode = u != null ? u.UomCode : null,
                                        IsActive = p.IsActive
                                    }).ToListAsync(cancellationToken);

        var packingByItem = packingDetails.ToDictionary(p => p.ItemId, p => p);

        foreach (var item in items)
        {
            if (mappingsByItem.TryGetValue(item.Id, out var pmList))
            {
                item.PlantMappings = pmList;
            }

            if (packingByItem.TryGetValue(item.Id, out var pack))
            {
                item.PackingDetails = pack;
            }
        }

        return items;
    }
}
