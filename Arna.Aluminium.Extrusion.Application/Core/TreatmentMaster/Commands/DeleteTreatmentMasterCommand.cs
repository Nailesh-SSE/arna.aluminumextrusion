using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;

public record DeleteTreatmentMasterCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteTreatmentMasterCommandHandler : IRequestHandler<DeleteTreatmentMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteTreatmentMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteTreatmentMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TreatmentMaster
            .FirstOrDefaultAsync(t => t.Id == request.Id && !t.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Treatment not found.");

        var hasMappings = await _context.FinishTreatmentMapping
            .AnyAsync(m => m.TreatmentMasterId == request.Id && !m.IsDelete, cancellationToken);

        if (hasMappings)
            return Result.Failure("Cannot delete Treatment as it is currently assigned to one or more active Finish specifications referencing it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Treatment deleted successfully.");
    }
}
