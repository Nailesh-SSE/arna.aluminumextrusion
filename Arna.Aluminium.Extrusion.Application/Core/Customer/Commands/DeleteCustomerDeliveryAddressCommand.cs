using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public record DeleteCustomerDeliveryAddressCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteCustomerDeliveryAddressCommandHandler : IRequestHandler<DeleteCustomerDeliveryAddressCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteCustomerDeliveryAddressCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteCustomerDeliveryAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await _context.CustomerDeliveryAddress
            .FirstOrDefaultAsync(a => a.Id == request.Id && !a.IsDelete, cancellationToken);

        if (address == null)
            return Result.Failure("Delivery address not found.");

        var hasOrders = await _context.SalesOrder
            .AnyAsync(o => o.ShipToAddressId == request.Id && !o.IsDelete, cancellationToken);

        if (hasOrders)
            return Result.Failure("Cannot delete delivery address because sales orders have been placed using it.");

        address.IsDelete = true;
        address.IsActive = false;
        address.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        address.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Delivery address deleted successfully.");
    }
}
