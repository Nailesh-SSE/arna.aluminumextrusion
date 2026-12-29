using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingType.Queries;

public record GetAllPackingTypesQuery(int BranchId = 0) : IRequest<List<PackingTypeDto>>;

public class GetAllPackingTypesQueryHandler : IRequestHandler<GetAllPackingTypesQuery, List<PackingTypeDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllPackingTypesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<PackingTypeDto>> Handle(GetAllPackingTypesQuery request, CancellationToken cancellationToken)
    {
        var query = from p in _context.PackingType.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on p.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    where !p.IsDelete && p.IsActive
                    select new PackingTypeDto
                    {
                        Id = p.Id,
                        BranchId = p.BranchId,
                        BranchName = comp != null ? comp.Name : string.Empty,
                        PackingTypeCode = p.PackingTypeCode,
                        PackingTypeName = p.PackingTypeName,
                        Description = p.Description,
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

        return await query.OrderBy(p => p.PackingTypeCode).ToListAsync(cancellationToken);
    }
}
