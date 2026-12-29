using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Queries;

public record GetAllPlantsQuery(int BranchId = 0) : IRequest<List<PlantDto>>;

public class GetAllPlantsQueryHandler : IRequestHandler<GetAllPlantsQuery, List<PlantDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllPlantsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<PlantDto>> Handle(GetAllPlantsQuery request, CancellationToken cancellationToken)
    {
        var query = from p in _context.Plant.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on p.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join s in _context.State.AsNoTracking() on p.StateId equals s.Id into stateGroup
                    from s in stateGroup.DefaultIfEmpty()
                    where !p.IsDelete && p.IsActive
                    select new PlantDto
                    {
                        Id = p.Id,
                        BranchId = p.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantCode = p.PlantCode,
                        PlantName = p.PlantName,
                        Address1 = p.Address1,
                        StateId = p.StateId,
                        StateName = s != null ? s.StateName : string.Empty,
                        City = p.City,
                        Pincode = p.Pincode,
                        IsActive = p.IsActive,
                        CreatedBy = p.CreatedBy,
                        CreatedOn = p.CreatedOn,
                        UpdatedBy = p.UpdatedBy,
                        UpdatedOn = p.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(p => p.BranchId == request.BranchId);
        }

        return await query.OrderBy(p => p.PlantName).ToListAsync(cancellationToken);
    }
}
