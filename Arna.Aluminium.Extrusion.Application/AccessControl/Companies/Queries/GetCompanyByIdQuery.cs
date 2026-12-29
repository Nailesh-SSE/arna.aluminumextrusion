using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Queries;

public record GetCompanyByIdQuery(int Id) : IRequest<CompanyDto?>;

public class GetCompanyByIdQueryHandler : IRequestHandler<GetCompanyByIdQuery, CompanyDto?>
{
    private readonly IApplicationDbContext _context;

    public GetCompanyByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CompanyDto?> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        return await (from h in _context.Company.AsNoTracking()
                      where h.Id == request.Id && !h.IsDelete
                      join s in _context.State.AsNoTracking() on h.StateId equals s.Id into stateGroup
                      from s in stateGroup.DefaultIfEmpty()
                      select new CompanyDto
                      {
                          Id = h.Id,
                          CompanyCode = h.CompanyCode,
                          CompanyName = h.CompanyName,
                          Description = h.Description,
                          Address1 = h.Address1,
                          Address2 = h.Address2,
                          City = h.City,
                          StateId = h.StateId,
                          StateName = s != null ? s.StateName : string.Empty,
                          Country = h.Country,
                          Pincode = h.Pincode,
                          ContactPerson = h.ContactPerson,
                          PhoneNo = h.PhoneNo,
                          Email = h.Email,
                          GSTNo = h.GSTNo,
                          BranchCount = _context.Branch.Count(c => c.CompanyId == h.Id && !c.IsDelete),
                          IsActive = h.IsActive,
                          CreatedBy = h.CreatedBy,
                          CreatedOn = h.CreatedOn,
                          UpdatedBy = h.UpdatedBy,
                          UpdatedOn = h.UpdatedOn
                      })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
