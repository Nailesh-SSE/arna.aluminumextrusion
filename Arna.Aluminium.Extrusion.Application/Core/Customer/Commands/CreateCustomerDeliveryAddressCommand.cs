using Arna.Aluminium.Extrusion.Domain.Entities.Core;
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

public class CreateCustomerDeliveryAddressCommand : IRequest<Result<int>>
{
    public CreateCustomerDeliveryAddressDto Dto { get; set; } = new();

    public CreateCustomerDeliveryAddressCommand() { }
    public CreateCustomerDeliveryAddressCommand(CreateCustomerDeliveryAddressDto dto) => Dto = dto;
}

public class CreateCustomerDeliveryAddressCommandHandler : IRequestHandler<CreateCustomerDeliveryAddressCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateCustomerDeliveryAddressCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateCustomerDeliveryAddressCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customer.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.CustomerId && !c.IsDelete, cancellationToken);

        if (customer == null)
            return Result<int>.Failure("Customer does not exist.");

        if (customer.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Customer does not belong to the selected branch.");

        var addressType = string.IsNullOrWhiteSpace(request.Dto.AddressType) ? "Shipping" : request.Dto.AddressType.Trim();

        if (request.Dto.IsDefault)
        {
            // Unset previous default of the same type for this customer
            var existingDefaults = await _context.CustomerDeliveryAddress
                .Where(a => a.CustomerId == request.Dto.CustomerId &&
                            a.AddressType == addressType &&
                            a.IsDefault &&
                            !a.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var prevDefault in existingDefaults)
            {
                prevDefault.IsDefault = false;
                prevDefault.UpdatedOn = DateTime.Now;
            }
        }

        var entity = new CustomerDeliveryAddress
        {
            BranchId = request.Dto.BranchId,
            CustomerId = request.Dto.CustomerId,
            AddressType = addressType,
            Address = request.Dto.Address.Trim(),
            City = string.IsNullOrWhiteSpace(request.Dto.City) ? null : request.Dto.City.Trim(),
            StateId = request.Dto.StateId > 0 ? request.Dto.StateId : null,
            Country = string.IsNullOrWhiteSpace(request.Dto.Country) ? "India" : request.Dto.Country.Trim(),
            Pincode = string.IsNullOrWhiteSpace(request.Dto.Pincode) ? null : request.Dto.Pincode.Trim(),
            IsDefault = request.Dto.IsDefault,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.CustomerDeliveryAddress.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Delivery address created successfully.");
    }
}
