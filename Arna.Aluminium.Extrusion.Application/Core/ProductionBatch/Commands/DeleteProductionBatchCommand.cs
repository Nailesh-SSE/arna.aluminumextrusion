using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;

public record DeleteProductionBatchCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProductionBatchCommandHandler : IRequestHandler<DeleteProductionBatchCommand, Result>
{
    private readonly IApplicationDbContext _context;
    public DeleteProductionBatchCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProductionBatchCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProductionBatch.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production batch not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus != "WIP")
            return Result.Failure($"Only Production Batches in WIP status can be deleted (current status: {currentStatus}).");

        bool hasDownstream = await _context.CuttingLogItem.AnyAsync(c => c.ProductionBatchId == entity.Id && !c.IsDelete, cancellationToken)
                          || await _context.ProductionOutput.AnyAsync(o => o.ProductionBatchId == entity.Id && !o.IsDelete, cancellationToken);
        if (hasDownstream)
            return Result.Failure("Cannot delete Production Batch because Cutting Logs or Production Outputs already reference it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Production batch deleted successfully.");
    }
}
