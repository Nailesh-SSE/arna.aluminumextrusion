using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Queries;

public record GetAllProcessMastersQuery(int BranchId = 0, string? Category = null) : IRequest<List<ProcessMasterDto>>;

public class GetAllProcessMastersQueryHandler : IRequestHandler<GetAllProcessMastersQuery, List<ProcessMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProcessMastersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProcessMasterDto>> Handle(GetAllProcessMastersQuery request, CancellationToken cancellationToken)
    {
        var query = from p in _context.ProcessMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on p.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where !p.IsDelete && p.IsActive
                    select new ProcessMasterDto
                    {
                        Id = p.Id,
                        BranchId = p.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        ProcessCode = p.ProcessCode,
                        ProcessName = p.ProcessName,
                        ProcessCategory = p.ProcessCategory,
                        Description = p.Description,
                        IsQualityRelevant = p.IsQualityRelevant,
                        IsWipStage = p.IsWipStage,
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

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var cat = request.Category.Trim();
            query = query.Where(p => p.ProcessCategory == cat);
        }

        return await query.OrderBy(p => p.ProcessName).ToListAsync(cancellationToken);
    }
}
