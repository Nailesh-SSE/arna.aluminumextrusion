using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;

public record DeleteProfileMasterCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProfileMasterCommandHandler : IRequestHandler<DeleteProfileMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProfileMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProfileMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProfileMaster
            .FirstOrDefaultAsync(p => p.Id == request.Id && (request.BranchId <= 0 || p.BranchId == request.BranchId) && !p.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Profile not found.");

        var hasDies = await _context.DieMaster
            .AnyAsync(d => d.ProfileId == request.Id && !d.IsDelete, cancellationToken);

        if (hasDies)
            return Result.Failure("Cannot delete Profile as active extrusion dies are referencing it.");

        var hasSalesOrders = await _context.SalesOrderItem
            .AnyAsync(s => s.ProfileId == request.Id && !s.IsDelete, cancellationToken);

        if (hasSalesOrders)
            return Result.Failure("Cannot delete Profile as active Sales Orders are referencing it.");

        var hasBOMs = await _context.BillOfMaterial
            .AnyAsync(b => b.ProfileId == request.Id && !b.IsDelete, cancellationToken);

        if (hasBOMs)
            return Result.Failure("Cannot delete Profile as active Bills of Material (BOM) are referencing it.");

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.IsDelete = true;
            entity.IsActive = false;
            entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
            entity.UpdatedOn = DateTime.Now;

            var dims = await _context.ProfileDimension
                .Where(d => d.ProfileId == request.Id && !d.IsDelete)
                .ToListAsync(cancellationToken);

            var dimIds = dims.Select(d => d.Id).ToList();
            var tolerances = await _context.ProfileTolerance
                .Where(t => dimIds.Contains(t.ProfileDimensionId) && !t.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var dim in dims)
            {
                dim.IsDelete = true;
                dim.IsActive = false;
                dim.UpdatedBy = entity.UpdatedBy;
                dim.UpdatedOn = DateTime.Now;
            }

            foreach (var tol in tolerances)
            {
                tol.IsDelete = true;
                tol.IsActive = false;
                tol.UpdatedBy = entity.UpdatedBy;
                tol.UpdatedOn = DateTime.Now;
            }

            var mappings = await _context.ProfilePlantMapping
                .Where(m => m.ProfileId == request.Id && !m.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var m in mappings)
            {
                m.IsDelete = true;
                m.IsActive = false;
                m.UpdatedBy = entity.UpdatedBy;
                m.UpdatedOn = DateTime.Now;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Profile and associated specifications deleted successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure($"Failed to delete profile: {ex.Message}");
        }
    }
}
