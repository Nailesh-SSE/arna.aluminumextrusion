using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public record DeleteCustomerCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteCustomerCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customer
            .FirstOrDefaultAsync(c => c.Id == request.Id && (request.BranchId <= 0 || c.BranchId == request.BranchId) && !c.IsDelete, cancellationToken);

        if (customer == null)
            return Result.Failure("Customer not found.");

        var hasOrders = await _context.SalesOrder
            .AnyAsync(o => o.CustomerId == request.Id && !o.IsDelete, cancellationToken);

        if (hasOrders)
            return Result.Failure("Cannot delete customer because they have active sales orders.");

        customer.IsDelete = true;
        customer.IsActive = false;
        customer.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        customer.UpdatedOn = DateTime.Now;

        // Also soft-delete associated delivery addresses
        var addresses = await _context.CustomerDeliveryAddress
            .Where(a => a.CustomerId == request.Id && !a.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var addr in addresses)
        {
            addr.IsDelete = true;
            addr.IsActive = false;
            addr.UpdatedBy = customer.UpdatedBy;
            addr.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Customer deleted successfully.");
    }
}
