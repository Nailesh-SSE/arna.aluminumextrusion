using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Queries;

public record GetAllCustomersQuery(int BranchId = 0) : IRequest<List<CustomerDto>>;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, List<CustomerDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCustomersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = from c in _context.Customer.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on c.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    where !c.IsDelete && c.IsActive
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
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(c => c.BranchId == request.BranchId);
        }

        var customers = await query.OrderBy(c => c.CustomerCode).ToListAsync(cancellationToken);

        if (customers.Any())
        {
            var customerIds = customers.Select(c => c.Id).ToList();
            var addresses = await (from a in _context.CustomerDeliveryAddress.AsNoTracking()
                                   join s in _context.State.AsNoTracking() on a.StateId equals s.Id into sGroup
                                   from s in sGroup.DefaultIfEmpty()
                                   where customerIds.Contains(a.CustomerId) && !a.IsDelete && a.IsActive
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
                                   }).ToListAsync(cancellationToken);

            var addressLookup = addresses.ToLookup(a => a.CustomerId);
            foreach (var cust in customers)
            {
                cust.Addresses = addressLookup[cust.Id].OrderByDescending(a => a.IsDefault).ThenBy(a => a.AddressType).ToList();
            }
        }

        return customers;
    }
}
