using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;

public record DeletePackingTypeCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeletePackingTypeCommandHandler : IRequestHandler<DeletePackingTypeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeletePackingTypeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeletePackingTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.PackingType
            .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Packing type not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Packing type deleted successfully.");
    }
}
