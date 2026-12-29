using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingType.Queries;

public record GetPackingTypeByIdQuery(int Id) : IRequest<PackingTypeDto?>;

public class GetPackingTypeByIdQueryHandler : IRequestHandler<GetPackingTypeByIdQuery, PackingTypeDto?>
{
    private readonly IApplicationDbContext _context;

    public GetPackingTypeByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<PackingTypeDto?> Handle(GetPackingTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await (from p in _context.PackingType.AsNoTracking()
                            join comp in _context.Branch.AsNoTracking() on p.BranchId equals comp.Id into compGroup
                            from comp in compGroup.DefaultIfEmpty()
                            where p.Id == request.Id && !p.IsDelete && p.IsActive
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
                            }).FirstOrDefaultAsync(cancellationToken);

        return result;
    }
}
