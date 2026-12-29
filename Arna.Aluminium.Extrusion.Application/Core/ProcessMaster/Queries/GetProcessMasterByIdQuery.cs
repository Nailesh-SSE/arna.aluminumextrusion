using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Queries;

public record GetProcessMasterByIdQuery(int Id) : IRequest<ProcessMasterDto?>;

public class GetProcessMasterByIdQueryHandler : IRequestHandler<GetProcessMasterByIdQuery, ProcessMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetProcessMasterByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ProcessMasterDto?> Handle(GetProcessMasterByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from p in _context.ProcessMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on p.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where p.Id == request.Id && !p.IsDelete && p.IsActive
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

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}
