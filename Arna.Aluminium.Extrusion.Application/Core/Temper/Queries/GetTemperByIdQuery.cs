using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Temper.Queries;

public record GetTemperByIdQuery(int Id) : IRequest<TemperDto?>;

public class GetTemperByIdQueryHandler : IRequestHandler<GetTemperByIdQuery, TemperDto?>
{
    private readonly IApplicationDbContext _context;

    public GetTemperByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<TemperDto?> Handle(GetTemperByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await (from t in _context.Temper.AsNoTracking()
                            join comp in _context.Branch.AsNoTracking() on t.BranchId equals comp.Id into compGroup
                            from comp in compGroup.DefaultIfEmpty()
                            where t.Id == request.Id && !t.IsDelete && t.IsActive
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
                            }).FirstOrDefaultAsync(cancellationToken);

        return result;
    }
}
