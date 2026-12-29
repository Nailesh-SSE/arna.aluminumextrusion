using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;

public record DeleteFinishMasterCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteFinishMasterCommandHandler : IRequestHandler<DeleteFinishMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteFinishMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteFinishMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.FinishMaster
            .FirstOrDefaultAsync(f => f.Id == request.Id && !f.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Finish not found.");

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.IsDelete = true;
            entity.IsActive = false;
            entity.UpdatedOn = DateTime.Now;

            var steps = await _context.FinishTreatmentMapping
                .Where(s => s.FinishMasterId == request.Id && !s.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var step in steps)
            {
                step.IsDelete = true;
                step.IsActive = false;
                step.UpdatedOn = DateTime.Now;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Finish and associated treatment steps deleted successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure($"Failed to delete finish: {ex.Message}");
        }
    }
}
