using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Queries;

public record GetBranchByIdQuery(int Id) : IRequest<BranchDto?>;

public class GetBranchByIdQueryHandler : IRequestHandler<GetBranchByIdQuery, BranchDto?>
{
    private readonly IApplicationDbContext _context;

    public GetBranchByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<BranchDto?> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
    {
        return await (from c in _context.Branch.AsNoTracking()
                      join s in _context.State.AsNoTracking() on c.StateId equals s.Id into stateGroup
                      from s in stateGroup.DefaultIfEmpty()
                      join ho in _context.Company.AsNoTracking() on c.CompanyId equals ho.Id into hoGroup
                      from ho in hoGroup.DefaultIfEmpty()
                      where c.Id == request.Id && !c.IsDelete && c.IsActive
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
                          CompanyId = c.CompanyId,
                          CompanyName = ho != null ? ho.CompanyName : string.Empty,
                          IsActive = c.IsActive,
                          CreatedBy = c.CreatedBy,
                          CreatedOn = c.CreatedOn,
                          UpdatedBy = c.UpdatedBy,
                          UpdatedOn = c.UpdatedOn
                      }).FirstOrDefaultAsync(cancellationToken);
    }
}
