using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;

public record DeleteMachineProcessMappingCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteMachineProcessMappingCommandHandler : IRequestHandler<DeleteMachineProcessMappingCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteMachineProcessMappingCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteMachineProcessMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MachineProcessMapping
            .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Machine Process Mapping not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Machine Process Mapping deleted successfully.");
    }
}
