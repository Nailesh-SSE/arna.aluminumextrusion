using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;
using System.Linq;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Queries;

public record GetAllWarehousesQuery(int BranchId = 0, int PlantId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<WarehouseDto>>;

public class GetAllWarehousesQueryHandler : IRequestHandler<GetAllWarehousesQuery, List<WarehouseDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllWarehousesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<WarehouseDto>> Handle(GetAllWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = from w in _context.Warehouse.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on w.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on w.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    where !w.IsDelete && w.IsActive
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

        if (request.BranchId > 0)
        {
            query = query.Where(w => w.BranchId == request.BranchId);
        }

        if (request.PlantId > 0)
        {
            query = query.Where(w => w.PlantId == request.PlantId);
        }

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
        {
            query = query.Where(w => request.AllowedPlantIds.Contains(w.PlantId));
        }

        return await query.OrderBy(w => w.WarehouseName).ToListAsync(cancellationToken);
    }
}
