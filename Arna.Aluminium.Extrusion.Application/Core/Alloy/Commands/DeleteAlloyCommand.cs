using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;

public record DeleteAlloyCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteAlloyCommandHandler : IRequestHandler<DeleteAlloyCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteAlloyCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteAlloyCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Alloy
            .FirstOrDefaultAsync(a => a.Id == request.Id && (request.BranchId <= 0 || a.BranchId == request.BranchId) && !a.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Alloy not found.");

        var hasProfiles = await _context.ProfileMaster
            .AnyAsync(p => p.AlloyId == request.Id && !p.IsDelete, cancellationToken);

        if (hasProfiles)
            return Result.Failure("Cannot delete Alloy as active Profiles are referencing it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Alloy deleted successfully.");
    }
}
