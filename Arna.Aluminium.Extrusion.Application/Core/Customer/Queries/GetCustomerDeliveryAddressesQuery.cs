using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Queries;

public record GetCustomerDeliveryAddressesQuery(int CustomerId, int BranchId = 0) : IRequest<List<CustomerDeliveryAddressDto>>;

public class GetCustomerDeliveryAddressesQueryHandler : IRequestHandler<GetCustomerDeliveryAddressesQuery, List<CustomerDeliveryAddressDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCustomerDeliveryAddressesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<CustomerDeliveryAddressDto>> Handle(GetCustomerDeliveryAddressesQuery request, CancellationToken cancellationToken)
    {
        return await (from a in _context.CustomerDeliveryAddress.AsNoTracking()
                      join c in _context.Customer.AsNoTracking() on a.CustomerId equals c.Id
                      join s in _context.State.AsNoTracking() on a.StateId equals s.Id into sGroup
                      from s in sGroup.DefaultIfEmpty()
                      where a.CustomerId == request.CustomerId && (request.BranchId <= 0 || a.BranchId == request.BranchId) && !a.IsDelete && a.IsActive
                      select new CustomerDeliveryAddressDto
                      {
                          Id = a.Id,
                          BranchId = a.BranchId,
                          CustomerId = a.CustomerId,
                          CustomerCode = c.CustomerCode,
                          CustomerName = c.BusinessName,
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
                      })
                      .OrderByDescending(a => a.IsDefault)
                      .ThenBy(a => a.AddressType)
                      .ToListAsync(cancellationToken);
    }
}
