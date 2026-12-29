using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Queries;

public record GetAlloyByIdQuery(int Id, int BranchId = 0) : IRequest<AlloyDto?>;

public class GetAlloyByIdQueryHandler : IRequestHandler<GetAlloyByIdQuery, AlloyDto?>
{
    private readonly IApplicationDbContext _context;

    public GetAlloyByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<AlloyDto?> Handle(GetAlloyByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await (from a in _context.Alloy.AsNoTracking()
                            join c in _context.Branch.AsNoTracking() on a.BranchId equals c.Id into compGroup
                            from c in compGroup.DefaultIfEmpty()
                            where a.Id == request.Id && (request.BranchId <= 0 || a.BranchId == request.BranchId) && !a.IsDelete && a.IsActive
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
                            }).FirstOrDefaultAsync(cancellationToken);

        return result;
    }
}
