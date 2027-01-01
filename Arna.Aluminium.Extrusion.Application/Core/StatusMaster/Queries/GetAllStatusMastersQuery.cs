using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Queries;

public record GetAllStatusMastersQuery(int BranchId = 0, string? StatusGroup = null) : IRequest<List<StatusMasterDto>>;

public class GetAllStatusMastersQueryHandler : IRequestHandler<GetAllStatusMastersQuery, List<StatusMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllStatusMastersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<StatusMasterDto>> Handle(GetAllStatusMastersQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.StatusMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where !s.IsDelete && s.IsActive
                    select new StatusMasterDto
                    {
                        Id = s.Id,
                        BranchId = s.BranchId ?? 0,
                        BranchName = c != null ? c.Name : "Global",
                        StatusCode = s.StatusCode,
                        StatusName = s.StatusName,
                        StatusGroup = s.StatusGroup,
                        Description = s.Description,
                        IsActive = s.IsActive,
                        CreatedBy = s.CreatedBy,
                        CreatedOn = s.CreatedOn,
                        UpdatedBy = s.UpdatedBy,
                        UpdatedOn = s.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            var hasBranchSpecific = await query.AnyAsync(s => s.BranchId == request.BranchId, cancellationToken);
            if (hasBranchSpecific)
            {
                query = query.Where(s => s.BranchId == request.BranchId);
            }
            else
            {
                query = query.Where(s => s.BranchId == 0);
            }
        }

        if (!string.IsNullOrWhiteSpace(request.StatusGroup))
        {
            var sg = request.StatusGroup.Trim();
            query = query.Where(s => s.StatusGroup == sg);
        }

        return await query.OrderBy(s => s.StatusGroup).ThenBy(s => s.StatusName).ToListAsync(cancellationToken);
    }
}
