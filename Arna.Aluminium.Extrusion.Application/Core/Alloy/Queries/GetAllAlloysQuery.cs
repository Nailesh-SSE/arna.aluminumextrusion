using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Queries;

public record GetAllAlloysQuery(int BranchId = 0) : IRequest<List<AlloyDto>>;

public class GetAllAlloysQueryHandler : IRequestHandler<GetAllAlloysQuery, List<AlloyDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllAlloysQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<AlloyDto>> Handle(GetAllAlloysQuery request, CancellationToken cancellationToken)
    {
        var query = from a in _context.Alloy.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on a.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where !a.IsDelete && a.IsActive
                    select new AlloyDto
                    {
                        Id = a.Id,
                        BranchId = a.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        AlloyCode = a.AlloyCode,
                        AlloyName = a.AlloyName,
                        StandardName = a.StandardName,
                        Description = a.Description,
                        IsActive = a.IsActive,
                        CreatedBy = a.CreatedBy,
                        CreatedOn = a.CreatedOn,
                        UpdatedBy = a.UpdatedBy,
                        UpdatedOn = a.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(a => a.BranchId == request.BranchId);
        }

        return await query.OrderBy(a => a.AlloyCode).ToListAsync(cancellationToken);
    }
}
