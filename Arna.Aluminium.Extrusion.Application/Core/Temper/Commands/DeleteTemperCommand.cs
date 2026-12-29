using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;

public record DeleteTemperCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteTemperCommandHandler : IRequestHandler<DeleteTemperCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteTemperCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteTemperCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Temper
            .FirstOrDefaultAsync(t => t.Id == request.Id && !t.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Temper not found.");

        var hasProfiles = await _context.ProfileMaster
            .AnyAsync(p => p.TemperId == request.Id && !p.IsDelete, cancellationToken);

        if (hasProfiles)
            return Result.Failure("Cannot delete Temper as active Profiles are referencing it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Temper deleted successfully.");
    }
}
