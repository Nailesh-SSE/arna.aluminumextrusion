using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Queries;

public record GetPlantsByBranchQuery(int BranchId) : IRequest<List<PlantDto>>;

public class GetPlantsByBranchQueryHandler : IRequestHandler<GetPlantsByBranchQuery, List<PlantDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPlantsByBranchQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<PlantDto>> Handle(GetPlantsByBranchQuery request, CancellationToken cancellationToken)
    {
        return await (from plant in _context.Plant.AsNoTracking()
                      join c in _context.Branch.AsNoTracking() on plant.BranchId equals c.Id into compGroup
                      from c in compGroup.DefaultIfEmpty()
                      join s in _context.State.AsNoTracking() on plant.StateId equals s.Id into stateGroup
                      from s in stateGroup.DefaultIfEmpty()
                      where plant.BranchId == request.BranchId && !plant.IsDelete && plant.IsActive
                      orderby plant.PlantName
                      select new PlantDto
                      {
                          Id = plant.Id,
                          BranchId = plant.BranchId,
                          BranchName = c != null ? c.Name : string.Empty,
                          PlantCode = plant.PlantCode,
                          PlantName = plant.PlantName,
                          Address1 = plant.Address1,
                          StateId = plant.StateId,
                          StateName = s != null ? s.StateName : string.Empty,
                          City = plant.City,
                          Pincode = plant.Pincode,
                          IsActive = plant.IsActive,
                          CreatedBy = plant.CreatedBy,
                          CreatedOn = plant.CreatedOn,
                          UpdatedBy = plant.UpdatedBy,
                          UpdatedOn = plant.UpdatedOn
                      }).ToListAsync(cancellationToken);
    }
}
