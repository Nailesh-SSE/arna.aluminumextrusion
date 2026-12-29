using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Queries;

public record GetWarehouseByIdQuery(int Id, int BranchId = 0) : IRequest<WarehouseDto?>;

public class GetWarehouseByIdQueryHandler : IRequestHandler<GetWarehouseByIdQuery, WarehouseDto?>
{
    private readonly IApplicationDbContext _context;

    public GetWarehouseByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<WarehouseDto?> Handle(GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from w in _context.Warehouse.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on w.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on w.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    where w.Id == request.Id && (request.BranchId <= 0 || w.BranchId == request.BranchId) && !w.IsDelete && w.IsActive
                    select new WarehouseDto
                    {
                        Id = w.Id,
                        BranchId = w.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = w.PlantId,
                        PlantName = p != null ? p.PlantName : string.Empty,
                        WarehouseCode = w.WarehouseCode,
                        WarehouseName = w.WarehouseName,
                        WarehouseType = w.WarehouseType,
                        IsActive = w.IsActive,
                        CreatedBy = w.CreatedBy,
                        CreatedOn = w.CreatedOn,
                        UpdatedBy = w.UpdatedBy,
                        UpdatedOn = w.UpdatedOn
                    };

        var warehouse = await query.FirstOrDefaultAsync(cancellationToken);
        if (warehouse != null)
        {
            var locations = await _context.WarehouseLocation.AsNoTracking()
                .Where(l => l.WarehouseId == warehouse.Id && !l.IsDelete && l.IsActive)
                .OrderBy(l => l.LocationCode)
                .Select(l => new WarehouseLocationDto
                {
                    Id = l.Id,
                    WarehouseId = l.WarehouseId,
                    WarehouseCode = warehouse.WarehouseCode,
                    WarehouseName = warehouse.WarehouseName,
                    BranchId = warehouse.BranchId,
                    BranchName = warehouse.BranchName,
                    PlantId = warehouse.PlantId,
                    PlantName = warehouse.PlantName,
                    LocationCode = l.LocationCode,
                    LocationName = l.LocationName,
                    LocationType = l.LocationType,
                    IsActive = l.IsActive,
                    CreatedBy = l.CreatedBy,
                    CreatedOn = l.CreatedOn,
                    UpdatedBy = l.UpdatedBy,
                    UpdatedOn = l.UpdatedOn
                })
                .ToListAsync(cancellationToken);

            warehouse.Locations = locations;
            warehouse.LocationCount = locations.Count;
        }

        return warehouse;
    }
}
