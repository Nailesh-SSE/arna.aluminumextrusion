using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Queries;

public record GetAllTreatmentsQuery(int BranchId = 0) : IRequest<List<TreatmentMasterDto>>;

public class GetAllTreatmentsQueryHandler : IRequestHandler<GetAllTreatmentsQuery, List<TreatmentMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTreatmentsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<TreatmentMasterDto>> Handle(GetAllTreatmentsQuery request, CancellationToken cancellationToken)
    {
        var query = from t in _context.TreatmentMaster.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on t.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    where !t.IsDelete && t.IsActive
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
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(t => t.BranchId == request.BranchId);
        }

        return await query.OrderBy(t => t.TreatmentCode).ToListAsync(cancellationToken);
    }
}
