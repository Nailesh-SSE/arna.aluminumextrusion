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

public class CreateCustomerCommand : IRequest<Result<int>>
{
    public CreateCustomerDto Dto { get; set; } = new();

    public CreateCustomerCommand() { }
    public CreateCustomerCommand(CreateCustomerDto dto) => Dto = dto;
}

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateCustomerCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var codeExists = await _context.Customer
            .AnyAsync(c => c.BranchId == request.Dto.BranchId &&
                           c.CustomerCode.ToLower() == request.Dto.CustomerCode.Trim().ToLower() &&
                           !c.IsDelete, cancellationToken);

        if (codeExists)
            return Result<int>.Failure("A customer with this code already exists for the branch.");

        var customer = new Domain.Entities.Core.Customer
        {
            BranchId = request.Dto.BranchId,
            CustomerCode = request.Dto.CustomerCode.Trim().ToUpper(),
            BusinessName = request.Dto.BusinessName.Trim(),
            ContactPersonName = request.Dto.ContactPersonName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Dto.Email) ? null : request.Dto.Email.Trim(),
            PhoneNo = string.IsNullOrWhiteSpace(request.Dto.PhoneNo) ? null : request.Dto.PhoneNo.Trim(),
            GSTNo = string.IsNullOrWhiteSpace(request.Dto.GSTNo) ? null : request.Dto.GSTNo.Trim().ToUpper(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Customer.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        // Handle addresses if supplied
        if (request.Dto.Addresses != null && request.Dto.Addresses.Any())
        {
            var defaultCountByType = request.Dto.Addresses
                .Where(a => a.IsDefault)
                .GroupBy(a => a.AddressType.Trim().ToLower())
                .ToDictionary(g => g.Key, g => g.Count());

            if (defaultCountByType.Values.Any(count => count > 1))
            {
                return Result<int>.Failure("Multiple default addresses of the same type cannot be set.");
            }

            foreach (var addrDto in request.Dto.Addresses)
            {
                var address = new CustomerDeliveryAddress
                {
                    BranchId = request.Dto.BranchId,
                    CustomerId = customer.Id,
                    AddressType = string.IsNullOrWhiteSpace(addrDto.AddressType) ? "Shipping" : addrDto.AddressType.Trim(),
                    Address = addrDto.Address.Trim(),
                    City = string.IsNullOrWhiteSpace(addrDto.City) ? null : addrDto.City.Trim(),
                    StateId = addrDto.StateId > 0 ? addrDto.StateId : null,
                    Country = string.IsNullOrWhiteSpace(addrDto.Country) ? "India" : addrDto.Country.Trim(),
                    Pincode = string.IsNullOrWhiteSpace(addrDto.Pincode) ? null : addrDto.Pincode.Trim(),
                    IsDefault = addrDto.IsDefault,
                    IsActive = addrDto.IsActive,
                    IsDelete = false,
                    CreatedBy = customer.CreatedBy,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = customer.CreatedBy,
                    UpdatedOn = DateTime.Now
                };
                _context.CustomerDeliveryAddress.Add(address);
            }
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Result<int>.Success(customer.Id, "Customer created successfully.");
    }
}
