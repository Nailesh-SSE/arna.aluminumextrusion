using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;

public record DeleteItemMasterCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteItemMasterCommandHandler : IRequestHandler<DeleteItemMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteItemMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteItemMasterCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await _context.ItemMaster
                .FirstOrDefaultAsync(i => i.Id == request.Id && (request.BranchId <= 0 || i.BranchId == request.BranchId) && !i.IsDelete, ct);

            if (entity == null)
                return Result.Failure("Item not found.");

            var hasProfiles = await _context.ProfileMaster
                .AnyAsync(p => p.ItemId == request.Id && !p.IsDelete, ct);

            if (hasProfiles)
                return Result.Failure("Cannot delete Item as active Profiles are referencing it.");

            var hasSalesOrders = await _context.SalesOrderItem
                .AnyAsync(s => s.ItemId == request.Id && !s.IsDelete, ct);

            if (hasSalesOrders)
                return Result.Failure("Cannot delete Item as active Sales Orders are referencing it.");

            var hasBOMComponents = await _context.BillOfMaterialItem
                .AnyAsync(b => b.ComponentItemId == request.Id && !b.IsDelete, ct);

            if (hasBOMComponents)
                return Result.Failure("Cannot delete Item as active Bills of Material (BOM) are referencing it as a component.");

            var hasBOMParents = await _context.BillOfMaterial
                .AnyAsync(b => b.ParentItemId == request.Id && !b.IsDelete, ct);

            if (hasBOMParents)
                return Result.Failure("Cannot delete Item as active Bills of Material (BOM) are referencing it as the parent item.");

            entity.IsDelete = true;
            entity.IsActive = false;
            entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
            entity.UpdatedOn = DateTime.Now;

            var mappings = await _context.ItemPlantMapping
                .Where(m => m.ItemId == request.Id && !m.IsDelete)
                .ToListAsync(ct);

            foreach (var m in mappings)
            {
                m.IsDelete = true;
                m.IsActive = false;
                m.UpdatedBy = entity.UpdatedBy;
                m.UpdatedOn = DateTime.Now;
            }

            var packing = await _context.PackingMaterial
                .FirstOrDefaultAsync(p => p.ItemId == request.Id && !p.IsDelete, ct);

            if (packing != null)
            {
                packing.IsDelete = true;
                packing.IsActive = false;
                packing.UpdatedBy = entity.UpdatedBy;
                packing.UpdatedOn = DateTime.Now;
            }

            await _context.SaveChangesAsync(ct);
            return Result.Success("Item and associated mappings deleted successfully.");
        }, cancellationToken);
    }
}
