using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Commands;

public record DeleteWarehouseCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteWarehouseCommandHandler : IRequestHandler<DeleteWarehouseCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteWarehouseCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Warehouse
            .FirstOrDefaultAsync(w => w.Id == request.Id && !w.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Warehouse not found.");

        var hasLocations = await _context.WarehouseLocation
            .AnyAsync(l => l.WarehouseId == request.Id && !l.IsDelete, cancellationToken);

        if (hasLocations)
            return Result.Failure("Cannot delete Warehouse as locations exist inside it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Warehouse deleted successfully.");
    }
}
