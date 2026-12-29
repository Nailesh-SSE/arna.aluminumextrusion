using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public class UpdateCustomerDeliveryAddressCommand : IRequest<Result>
{
    public UpdateCustomerDeliveryAddressDto Dto { get; set; } = new();

    public UpdateCustomerDeliveryAddressCommand() { }
    public UpdateCustomerDeliveryAddressCommand(UpdateCustomerDeliveryAddressDto dto) => Dto = dto;
}

public class UpdateCustomerDeliveryAddressCommandHandler : IRequestHandler<UpdateCustomerDeliveryAddressCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateCustomerDeliveryAddressCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateCustomerDeliveryAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await _context.CustomerDeliveryAddress
            .FirstOrDefaultAsync(a => a.Id == request.Dto.Id && !a.IsDelete, cancellationToken);

        if (address == null)
            return Result.Failure("Delivery address not found.");

        var customer = await _context.Customer.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.CustomerId && !c.IsDelete, cancellationToken);

        if (customer == null || customer.BranchId != request.Dto.BranchId)
            return Result.Failure("Customer does not belong to the selected branch.");

        var addressType = string.IsNullOrWhiteSpace(request.Dto.AddressType) ? "Shipping" : request.Dto.AddressType.Trim();

        if (request.Dto.IsDefault)
        {
            var otherDefaults = await _context.CustomerDeliveryAddress
                .Where(a => a.CustomerId == request.Dto.CustomerId &&
                            a.Id != request.Dto.Id &&
                            a.AddressType == addressType &&
                            a.IsDefault &&
                            !a.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var other in otherDefaults)
            {
                other.IsDefault = false;
                other.UpdatedOn = DateTime.Now;
            }
        }

        address.BranchId = request.Dto.BranchId;
        address.CustomerId = request.Dto.CustomerId;
        address.AddressType = addressType;
        address.Address = request.Dto.Address.Trim();
        address.City = string.IsNullOrWhiteSpace(request.Dto.City) ? null : request.Dto.City.Trim();
        address.StateId = request.Dto.StateId > 0 ? request.Dto.StateId : null;
        address.Country = string.IsNullOrWhiteSpace(request.Dto.Country) ? "India" : request.Dto.Country.Trim();
        address.Pincode = string.IsNullOrWhiteSpace(request.Dto.Pincode) ? null : request.Dto.Pincode.Trim();
        address.IsDefault = request.Dto.IsDefault;
        address.IsActive = request.Dto.IsActive;
        address.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        address.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Delivery address updated successfully.");
    }
}
