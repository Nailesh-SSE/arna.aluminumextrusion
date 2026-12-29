using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Queries;

public record GetAllFinishesQuery(int BranchId = 0, int PlantId = 0) : IRequest<List<FinishMasterDto>>;

public class GetAllFinishesQueryHandler : IRequestHandler<GetAllFinishesQuery, List<FinishMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllFinishesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FinishMasterDto>> Handle(GetAllFinishesQuery request, CancellationToken cancellationToken)
    {
        var query = from f in _context.FinishMaster.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on f.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    join pl in _context.Plant.AsNoTracking() on f.PlantId equals pl.Id into plGroup
                    from pl in plGroup.DefaultIfEmpty()
                    where !f.IsDelete && f.IsActive
                    select new FinishMasterDto
                    {
                        Id = f.Id,
                        BranchId = f.BranchId,
                        BranchName = comp != null ? comp.Name : string.Empty,
                        PlantId = f.PlantId,
                        PlantName = pl != null ? pl.PlantName : string.Empty,
                        FinishCode = f.FinishCode,
                        FinishName = f.FinishName,
                        FinishCategory = f.FinishCategory,
                        Description = f.Description,
                        IsActive = f.IsActive,
                        CreatedBy = f.CreatedBy,
                        CreatedOn = f.CreatedOn,
                        UpdatedBy = f.UpdatedBy,
                        UpdatedOn = f.UpdatedOn,
                        TreatmentStepCount = _context.FinishTreatmentMapping.Count(s => s.FinishMasterId == f.Id && !s.IsDelete && s.IsActive)
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(f => f.BranchId == request.BranchId);
        }

        if (request.PlantId > 0)
        {
            query = query.Where(f => f.PlantId == request.PlantId);
        }

        return await query.OrderBy(f => f.FinishCode).ToListAsync(cancellationToken);
    }
}
