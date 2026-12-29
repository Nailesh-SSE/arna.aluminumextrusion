using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;

public record DeleteMachineTypeCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteMachineTypeCommandHandler : IRequestHandler<DeleteMachineTypeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteMachineTypeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteMachineTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MachineType
            .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Machine Type not found.");

        var hasMachines = await _context.Machine
            .AnyAsync(m => m.MachineTypeId == request.Id && !m.IsDelete, cancellationToken);

        if (hasMachines)
            return Result.Failure("Cannot delete Machine Type as machines are associated with it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Machine Type deleted successfully.");
    }
}
