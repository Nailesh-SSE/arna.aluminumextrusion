using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Queries;

public record GetWarehouseLocationsByWarehouseQuery(int WarehouseId) : IRequest<List<WarehouseLocationDto>>;

public class GetWarehouseLocationsByWarehouseQueryHandler : IRequestHandler<GetWarehouseLocationsByWarehouseQuery, List<WarehouseLocationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetWarehouseLocationsByWarehouseQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<WarehouseLocationDto>> Handle(GetWarehouseLocationsByWarehouseQuery request, CancellationToken cancellationToken)
    {
        var query = from l in _context.WarehouseLocation.AsNoTracking()
                    join w in _context.Warehouse.AsNoTracking() on l.WarehouseId equals w.Id into whGroup
                    from w in whGroup.DefaultIfEmpty()
                    join c in _context.Branch.AsNoTracking() on w.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on w.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    where l.WarehouseId == request.WarehouseId && l.IsActive && !l.IsDelete
                    select new WarehouseLocationDto
                    {
                        Id = l.Id,
                        WarehouseId = l.WarehouseId,
                        WarehouseCode = w != null ? w.WarehouseCode : string.Empty,
                        WarehouseName = w != null ? w.WarehouseName : string.Empty,
                        BranchId = w != null ? w.BranchId : 0,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = w != null ? w.PlantId : 0,
                        PlantName = p != null ? p.PlantName : string.Empty,
                        LocationCode = l.LocationCode,
                        LocationName = l.LocationName,
                        LocationType = l.LocationType,
                        IsActive = l.IsActive,
                        CreatedBy = l.CreatedBy,
                        CreatedOn = l.CreatedOn,
                        UpdatedBy = l.UpdatedBy,
                        UpdatedOn = l.UpdatedOn
                    };

        return await query.OrderBy(l => l.LocationCode).ToListAsync(cancellationToken);
    }
}
