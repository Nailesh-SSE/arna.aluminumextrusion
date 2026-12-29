using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Queries;

public record GetAllUomsQuery(int BranchId = 0) : IRequest<List<UomDto>>;

public class GetAllUomsQueryHandler : IRequestHandler<GetAllUomsQuery, List<UomDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUomsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<UomDto>> Handle(GetAllUomsQuery request, CancellationToken cancellationToken)
    {
        var query = from u in _context.Uom.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on u.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where !u.IsDelete && u.IsActive
                    select new UomDto
                    {
                        Id = u.Id,
                        BranchId = u.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        UomCode = u.UomCode,
                        UomName = u.UomName,
                        UomCategory = u.UomCategory,
                        IsBaseUnit = u.IsBaseUnit,
                        ConversionFactorToBase = u.ConversionFactorToBase,
                        IsActive = u.IsActive,
                        CreatedBy = u.CreatedBy,
                        CreatedOn = u.CreatedOn,
                        UpdatedBy = u.UpdatedBy,
                        UpdatedOn = u.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(u => u.BranchId == request.BranchId);
        }

        return await query.OrderBy(u => u.UomCategory).ThenBy(u => u.UomName).ToListAsync(cancellationToken);
    }
}
