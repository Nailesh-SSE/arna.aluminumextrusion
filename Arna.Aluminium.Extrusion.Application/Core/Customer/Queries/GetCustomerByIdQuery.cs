using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Queries;

public record GetCustomerByIdQuery(int Id, int BranchId = 0) : IRequest<CustomerDto?>;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly IApplicationDbContext _context;

    public GetCustomerByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var cust = await (from c in _context.Customer.AsNoTracking()
                          join comp in _context.Branch.AsNoTracking() on c.BranchId equals comp.Id into compGroup
                          from comp in compGroup.DefaultIfEmpty()
                          where c.Id == request.Id && (request.BranchId <= 0 || c.BranchId == request.BranchId) && !c.IsDelete && c.IsActive
                          select new CustomerDto
                          {
                              Id = c.Id,
                              BranchId = c.BranchId,
                              BranchName = comp != null ? comp.Name : string.Empty,
                              CustomerCode = c.CustomerCode,
                              BusinessName = c.BusinessName,
                              ContactPersonName = c.ContactPersonName,
                              Email = c.Email,
                              PhoneNo = c.PhoneNo,
                              GSTNo = c.GSTNo,
                              IsActive = c.IsActive,
                              CreatedBy = c.CreatedBy,
                              CreatedOn = c.CreatedOn,
                              UpdatedBy = c.UpdatedBy,
                              UpdatedOn = c.UpdatedOn
                          }).FirstOrDefaultAsync(cancellationToken);

        if (cust == null) return null;

        cust.Addresses = await (from a in _context.CustomerDeliveryAddress.AsNoTracking()
                                join s in _context.State.AsNoTracking() on a.StateId equals s.Id into sGroup
                                from s in sGroup.DefaultIfEmpty()
                                where a.CustomerId == cust.Id && !a.IsDelete && a.IsActive
                                select new CustomerDeliveryAddressDto
                                {
                                    Id = a.Id,
                                    BranchId = a.BranchId,
                                    CustomerId = a.CustomerId,
                                    AddressType = a.AddressType,
                                    Address = a.Address,
                                    City = a.City,
                                    StateId = a.StateId,
                                    StateName = s != null ? s.StateName : null,
                                    Country = a.Country,
                                    Pincode = a.Pincode,
                                    IsDefault = a.IsDefault,
                                    IsActive = a.IsActive,
                                    CreatedOn = a.CreatedOn
                                }).OrderByDescending(a => a.IsDefault).ThenBy(a => a.AddressType).ToListAsync(cancellationToken);

        return cust;
    }
}
