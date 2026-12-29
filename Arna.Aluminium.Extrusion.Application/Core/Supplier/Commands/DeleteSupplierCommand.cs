using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;

public record DeleteSupplierCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteSupplierCommandHandler : IRequestHandler<DeleteSupplierCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteSupplierCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Supplier
            .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Supplier not found.");

        var hasGoodsReceipts = await _context.GoodsReceipt
            .AnyAsync(g => g.SupplierId == request.Id && !g.IsDelete, cancellationToken);
        if (hasGoodsReceipts)
            return Result.Failure("Cannot delete supplier because goods receipt records exist for this supplier.");

        var hasLots = await _context.RawMaterialLot
            .AnyAsync(l => l.SupplierId == request.Id && !l.IsDelete, cancellationToken);
        if (hasLots)
            return Result.Failure("Cannot delete supplier because raw material lots are associated with this supplier.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Supplier deleted successfully.");
    }
}

