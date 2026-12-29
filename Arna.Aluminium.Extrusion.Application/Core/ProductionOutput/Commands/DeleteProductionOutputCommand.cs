using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Commands;

public record DeleteProductionOutputCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProductionOutputCommandHandler : IRequestHandler<DeleteProductionOutputCommand, Result>
{
    private readonly IApplicationDbContext _context;
    public DeleteProductionOutputCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteProductionOutputCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProductionOutput.FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production output not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus is "POSTED" or "CANCELLED")
            return Result.Failure($"Cannot delete Production Output in '{currentStatus}' status.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await OperationSyncHelper.RecalculateAfterLogChangeAsync(_context, entity.ProductionOperationId, entity.UpdatedBy ?? 1, cancellationToken);
        return Result.Success("Production output deleted successfully.");
    }
}
