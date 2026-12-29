using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public class UpdateCustomerCommand : IRequest<Result>
{
    public UpdateCustomerDto Dto { get; set; } = new();

    public UpdateCustomerCommand() { }
    public UpdateCustomerCommand(UpdateCustomerDto dto) => Dto = dto;
}

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateCustomerCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customer
            .FirstOrDefaultAsync(c => c.Id == request.Dto.Id && !c.IsDelete, cancellationToken);

        if (customer == null)
            return Result.Failure("Customer not found.");

        var codeExists = await _context.Customer
            .AnyAsync(c => c.BranchId == request.Dto.BranchId &&
                           c.Id != request.Dto.Id &&
                           c.CustomerCode.ToLower() == request.Dto.CustomerCode.Trim().ToLower() &&
                           !c.IsDelete, cancellationToken);

        if (codeExists)
            return Result.Failure("A customer with this code already exists for the branch.");

        customer.BranchId = request.Dto.BranchId;
        customer.CustomerCode = request.Dto.CustomerCode.Trim().ToUpper();
        customer.BusinessName = request.Dto.BusinessName.Trim();
        customer.ContactPersonName = request.Dto.ContactPersonName.Trim();
        customer.Email = string.IsNullOrWhiteSpace(request.Dto.Email) ? null : request.Dto.Email.Trim();
        customer.PhoneNo = string.IsNullOrWhiteSpace(request.Dto.PhoneNo) ? null : request.Dto.PhoneNo.Trim();
        customer.GSTNo = string.IsNullOrWhiteSpace(request.Dto.GSTNo) ? null : request.Dto.GSTNo.Trim().ToUpper();
        customer.IsActive = request.Dto.IsActive;
        customer.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        customer.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Customer updated successfully.");
    }
}
