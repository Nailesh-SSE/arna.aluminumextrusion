using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;

public record DeleteDieMasterCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteDieMasterCommandHandler : IRequestHandler<DeleteDieMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteDieMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteDieMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.DieMaster
            .FirstOrDefaultAsync(d => d.Id == request.Id && (request.BranchId <= 0 || d.BranchId == request.BranchId) && !d.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Die not found.");

        var inBOMs = await _context.BOMDieAssignment
            .AnyAsync(b => b.DieId == request.Id && !b.IsDelete, cancellationToken);

        if (inBOMs)
            return Result.Failure("Cannot delete Die as it is actively assigned to a Bill of Material (BOM).");

        if (await _context.DieBluePrints.AnyAsync(x => x.DieId == request.Id && !x.IsDelete, cancellationToken) ||
            await _context.DiePreparation.AnyAsync(x => x.DieId == request.Id && !x.IsDelete, cancellationToken) ||
            await _context.DieTrial.AnyAsync(x => x.DieId == request.Id && !x.IsDelete, cancellationToken) ||
            await _context.TechnicalFeasibilityReview.AnyAsync(x => x.RequiredDieId == request.Id && !x.IsDelete, cancellationToken) ||
            await _context.ProductionOrderItem.AnyAsync(x => x.DieId == request.Id && !x.IsDelete, cancellationToken))
            return Result.Failure("Die is referenced by tooling, review or production records.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Die deleted successfully.");
    }
}
