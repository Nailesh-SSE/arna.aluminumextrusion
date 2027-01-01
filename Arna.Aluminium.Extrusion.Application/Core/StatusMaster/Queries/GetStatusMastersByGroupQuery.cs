using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Queries;

public record GetStatusMastersByGroupQuery(string StatusGroup, int BranchId = 0) : IRequest<List<StatusMasterDto>>;

public class GetStatusMastersByGroupQueryHandler : IRequestHandler<GetStatusMastersByGroupQuery, List<StatusMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetStatusMastersByGroupQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<StatusMasterDto>> Handle(GetStatusMastersByGroupQuery request, CancellationToken cancellationToken)
    {
        var normalizedGroup = request.StatusGroup.Trim().ToUpperInvariant();

        var query = from s in _context.StatusMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where s.StatusGroup == normalizedGroup &&
                          s.IsActive && !s.IsDelete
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
                return await query
                    .Where(s => s.BranchId == request.BranchId)
                    .OrderBy(s => s.StatusName)
                    .ToListAsync(cancellationToken);
            }
        }

        var items = await query
            .OrderBy(s => s.BranchId)
            .ThenBy(s => s.Id)
            .ToListAsync(cancellationToken);

        return items
            .GroupBy(s => s.StatusCode, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderBy(s => s.StatusName)
            .ToList();
    }
}
