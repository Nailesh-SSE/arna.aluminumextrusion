using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Queries;

public record GetAllCompaniesQuery(int? FilterCompanyId = null) : IRequest<List<CompanyDto>>;

public class GetAllCompaniesQueryHandler : IRequestHandler<GetAllCompaniesQuery, List<CompanyDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCompaniesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<CompanyDto>> Handle(GetAllCompaniesQuery request, CancellationToken cancellationToken)
    {
        if (request.FilterCompanyId.HasValue && request.FilterCompanyId.Value < 0)
        {
            return new List<CompanyDto>();
        }

        var query = _context.Company.AsNoTracking()
            .Where(h => !h.IsDelete);

        if (request.FilterCompanyId.HasValue && request.FilterCompanyId.Value > 0)
        {
            query = query.Where(h => h.Id == request.FilterCompanyId.Value);
        }

        return await (from h in query
                      join s in _context.State.AsNoTracking() on h.StateId equals s.Id into stateGroup
                      from s in stateGroup.DefaultIfEmpty()
                      orderby h.CompanyName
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
            .ToListAsync(cancellationToken);
    }
}
