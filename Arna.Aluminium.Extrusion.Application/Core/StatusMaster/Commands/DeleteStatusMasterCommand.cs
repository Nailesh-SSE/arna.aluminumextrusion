using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;

public record DeleteStatusMasterCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteStatusMasterCommandHandler : IRequestHandler<DeleteStatusMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService? _statusLookupService;

    public DeleteStatusMasterCommandHandler(IApplicationDbContext context, IStatusLookupService? statusLookupService = null)
    {
        _context = context;
        _statusLookupService = statusLookupService;
    }

    public async Task<Result> Handle(DeleteStatusMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.StatusMaster
            .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Status not found.");

        var hasMachines = await _context.Machine
            .AnyAsync(m => m.StatusId == request.Id && !m.IsDelete, cancellationToken);

        if (hasMachines)
            return Result.Failure("Cannot delete Status as machines are associated with it.");

        var hasRoutes = await _context.ProcessRouteMaster
            .AnyAsync(r => r.StatusId == request.Id && !r.IsDelete, cancellationToken);

        if (hasRoutes)
            return Result.Failure("Cannot delete Status as routes are associated with it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        _statusLookupService?.InvalidateCache();
        return Result.Success("Status deleted successfully.");
    }
}
