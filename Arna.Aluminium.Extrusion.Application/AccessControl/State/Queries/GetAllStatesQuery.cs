using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.State.Queries;

public record GetAllStatesQuery(int BranchId = 0) : IRequest<List<StateDto>>;

public class GetAllStatesQueryHandler : IRequestHandler<GetAllStatesQuery, List<StateDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllStatesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<StateDto>> Handle(GetAllStatesQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.State.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where !s.IsDelete && s.IsActive
                    select new StateDto
                    {
                        Id = s.Id,
                        BranchId = s.BranchId ?? 0,
                        BranchName = c != null ? c.Name : "Global",
                        CountryCode = s.CountryCode,
                        StateCode = s.StateCode,
                        StateName = s.StateName,
                        IsActive = s.IsActive,
                        CreatedBy = s.CreatedBy,
                        CreatedOn = s.CreatedOn,
                        UpdatedBy = s.UpdatedBy,
                        UpdatedOn = s.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(s => s.BranchId == request.BranchId || s.BranchId == 0);
        }

        return await query.OrderBy(s => s.StateName).ToListAsync(cancellationToken);
    }
}
