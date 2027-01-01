using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Queries;

public record GetStatusMasterByIdQuery(int Id) : IRequest<StatusMasterDto?>;

public class GetStatusMasterByIdQueryHandler : IRequestHandler<GetStatusMasterByIdQuery, StatusMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetStatusMasterByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<StatusMasterDto?> Handle(GetStatusMasterByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.StatusMaster.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where s.Id == request.Id && !s.IsDelete && s.IsActive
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

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}
