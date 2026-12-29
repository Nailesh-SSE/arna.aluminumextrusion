using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;

public record DeleteWarehouseLocationCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteWarehouseLocationCommandHandler : IRequestHandler<DeleteWarehouseLocationCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteWarehouseLocationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteWarehouseLocationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.WarehouseLocation
            .FirstOrDefaultAsync(l => l.Id == request.Id && !l.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Warehouse Location not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Warehouse Location deleted successfully.");
    }
}
