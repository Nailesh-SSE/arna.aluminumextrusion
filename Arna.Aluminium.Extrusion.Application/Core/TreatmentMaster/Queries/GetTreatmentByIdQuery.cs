using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Queries;

public record GetTreatmentByIdQuery(int Id) : IRequest<TreatmentMasterDto?>;

public class GetTreatmentByIdQueryHandler : IRequestHandler<GetTreatmentByIdQuery, TreatmentMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetTreatmentByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<TreatmentMasterDto?> Handle(GetTreatmentByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await (from t in _context.TreatmentMaster.AsNoTracking()
                            join comp in _context.Branch.AsNoTracking() on t.BranchId equals comp.Id into compGroup
                            from comp in compGroup.DefaultIfEmpty()
                            where t.Id == request.Id && !t.IsDelete && t.IsActive
                            select new TreatmentMasterDto
                            {
                                Id = t.Id,
                                BranchId = t.BranchId,
                                BranchName = comp != null ? comp.Name : string.Empty,
                                TreatmentCode = t.TreatmentCode,
                                TreatmentName = t.TreatmentName,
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
