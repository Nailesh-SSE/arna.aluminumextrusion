using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public record DeleteUomCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteUomCommandHandler : IRequestHandler<DeleteUomCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteUomCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteUomCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Uom
            .FirstOrDefaultAsync(u => u.Id == request.Id && !u.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("UOM not found.");

        if (entity.IsBaseUnit)
        {
            var hasDerived = await _context.Uom.AnyAsync(u => u.BranchId == entity.BranchId &&
                                                              u.UomCategory == entity.UomCategory &&
                                                              !u.IsBaseUnit &&
                                                              !u.IsDelete, cancellationToken);
            if (hasDerived)
                return Result.Failure($"Cannot delete '{entity.UomCode}' because other units in {entity.UomCategory} depend on it as their base unit.");
        }

        var isUsedInItems = await _context.ItemMaster.AnyAsync(i => i.UomId == request.Id && !i.IsDelete, cancellationToken);
        if (isUsedInItems)
            return Result.Failure($"Cannot delete '{entity.UomCode}' because it is in use by active items in Item Master.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("UOM deleted successfully.");
    }
}
