using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRejection.Commands;

public record DeleteProductionRejectionCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProductionRejectionCommandHandler : IRequestHandler<DeleteProductionRejectionCommand, Result>
{
    private readonly IApplicationDbContext _context;
    public DeleteProductionRejectionCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProductionRejectionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProductionRejection.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production rejection not found.");
        var parentOpStatusId = await _context.ProductionOperation.AsNoTracking()
            .Where(op => op.Id == entity.ProductionOperationId && !op.IsDelete)
            .Select(op => (int?)op.StatusId)
            .FirstOrDefaultAsync(cancellationToken);
        var parentStatus = parentOpStatusId.HasValue
            ? await _context.StatusMaster.AsNoTracking()
                .Where(st => st.Id == parentOpStatusId.Value)
                .Select(st => new { st.StatusCode, st.StatusName })
                .FirstOrDefaultAsync(cancellationToken)
            : null;
        if (parentStatus?.StatusCode is "COMPLETED" or "CANCELLED")
            return Result.Failure($"Cannot delete production rejection because parent production operation is '{parentStatus.StatusName}'.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await OperationSyncHelper.RecalculateAfterLogChangeAsync(_context, entity.ProductionOperationId, entity.UpdatedBy ?? 1, cancellationToken);
        return Result.Success("Production rejection deleted successfully.");
    }
}
