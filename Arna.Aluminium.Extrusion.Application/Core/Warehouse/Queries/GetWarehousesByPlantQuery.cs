using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Queries;

public record GetWarehousesByPlantQuery(int PlantId, int BranchId = 0) : IRequest<List<WarehouseDto>>;

public class GetWarehousesByPlantQueryHandler : IRequestHandler<GetWarehousesByPlantQuery, List<WarehouseDto>>
{
    private readonly IApplicationDbContext _context;

    public GetWarehousesByPlantQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<WarehouseDto>> Handle(GetWarehousesByPlantQuery request, CancellationToken cancellationToken)
    {
        var query = from w in _context.Warehouse.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on w.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on w.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    where w.PlantId == request.PlantId && (request.BranchId <= 0 || w.BranchId == request.BranchId) && w.IsActive && !w.IsDelete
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
                        UpdatedOn = w.UpdatedOn,
                        LocationCount = _context.WarehouseLocation.Count(l => l.WarehouseId == w.Id && !l.IsDelete && l.IsActive)
                    };

        return await query.OrderBy(w => w.WarehouseName).ToListAsync(cancellationToken);
    }
}
