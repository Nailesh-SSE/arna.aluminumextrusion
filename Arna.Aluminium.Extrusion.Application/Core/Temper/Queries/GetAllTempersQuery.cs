using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Temper.Queries;

public record GetAllTempersQuery(int BranchId = 0) : IRequest<List<TemperDto>>;

public class GetAllTempersQueryHandler : IRequestHandler<GetAllTempersQuery, List<TemperDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTempersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<TemperDto>> Handle(GetAllTempersQuery request, CancellationToken cancellationToken)
    {
        var query = from t in _context.Temper.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on t.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    where !t.IsDelete && t.IsActive
                    select new TemperDto
                    {
                        Id = t.Id,
                        BranchId = t.BranchId,
                        BranchName = comp != null ? comp.Name : string.Empty,
                        TemperCode = t.TemperCode,
                        TemperName = t.TemperName,
                        TemperType = t.TemperType,
                        Description = t.Description,
                        IsActive = t.IsActive,
                        CreatedBy = t.CreatedBy,
                        CreatedOn = t.CreatedOn,
                        UpdatedBy = t.UpdatedBy,
                        UpdatedOn = t.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(t => t.BranchId == request.BranchId);
        }

        return await query.OrderBy(t => t.TemperCode).ToListAsync(cancellationToken);
    }
}
