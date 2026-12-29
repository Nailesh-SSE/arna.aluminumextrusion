using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Queries;

public record GetUomByIdQuery(int Id) : IRequest<UomDto?>;

public class GetUomByIdQueryHandler : IRequestHandler<GetUomByIdQuery, UomDto?>
{
    private readonly IApplicationDbContext _context;

    public GetUomByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<UomDto?> Handle(GetUomByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from u in _context.Uom.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on u.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where u.Id == request.Id && !u.IsDelete && u.IsActive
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

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}
