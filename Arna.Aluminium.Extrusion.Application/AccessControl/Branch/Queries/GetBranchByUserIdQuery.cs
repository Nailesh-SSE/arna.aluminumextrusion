using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Queries;

public record GetBranchByUserIdQuery(int UserId) : IRequest<List<BranchDto>>;

public class GetBranchByUserIdQueryHandler : IRequestHandler<GetBranchByUserIdQuery, List<BranchDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBranchByUserIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<BranchDto>> Handle(GetBranchByUserIdQuery request, CancellationToken cancellationToken)
    {
        var branchIds = await _context.UsersInRole
            .AsNoTracking()
            .Where(ur => ur.UserId == request.UserId && !ur.IsDelete && ur.IsActive && ur.BranchId.HasValue)
            .Select(ur => ur.BranchId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        var query = from c in _context.Branch.AsNoTracking()
                    join s in _context.State.AsNoTracking() on c.StateId equals s.Id into stateGroup
                    from s in stateGroup.DefaultIfEmpty()
                    where !c.IsDelete && c.IsActive
                    select new BranchDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        PhoneNo = c.PhoneNo,
                        Address1 = c.Address1,
                        Address2 = c.Address2,
                        StateId = c.StateId,
                        StateName = s != null ? s.StateName : string.Empty,
                        StateCode = s != null ? s.StateCode : string.Empty,
                        City = c.City,
                        Pincode = c.Pincode,
                        GSTNo = c.GSTNo,
                        Logo = c.Logo,
                        IsActive = c.IsActive
                    };

        if (branchIds.Any())
        {
            query = query.Where(c => branchIds.Contains(c.Id));
        }

        return await query.OrderBy(c => c.Name).ToListAsync(cancellationToken);
    }
}
