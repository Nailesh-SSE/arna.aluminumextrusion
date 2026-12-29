using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;

public class UpdateMachineProcessMappingCommand : IRequest<Result>
{
    public UpdateMachineProcessMappingDto Dto { get; set; } = new();

    public UpdateMachineProcessMappingCommand() { }
    public UpdateMachineProcessMappingCommand(UpdateMachineProcessMappingDto dto) => Dto = dto;
}

public class UpdateMachineProcessMappingCommandHandler : IRequestHandler<UpdateMachineProcessMappingCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateMachineProcessMappingCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateMachineProcessMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MachineProcessMapping
            .FirstOrDefaultAsync(m => m.Id == request.Dto.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Machine Process Mapping not found.");

        var exists = await _context.MachineProcessMapping
            .AnyAsync(m => m.MachineId == request.Dto.MachineId &&
                           m.ProcessId == request.Dto.ProcessId &&
                           m.Id != request.Dto.Id &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("This process mapping already exists for the selected machine.");

        if (request.Dto.IsDefaultProcess)
        {
            var otherDefaults = await _context.MachineProcessMapping
                .Where(m => m.MachineId == request.Dto.MachineId && m.Id != request.Dto.Id && m.IsDefaultProcess && !m.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var mapping in otherDefaults)
            {
                mapping.IsDefaultProcess = false;
            }
        }

        entity.BranchId = request.Dto.BranchId;
        entity.MachineId = request.Dto.MachineId;
        entity.ProcessId = request.Dto.ProcessId;
        entity.IsDefaultProcess = request.Dto.IsDefaultProcess;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Machine Process Mapping updated successfully.");
    }
}
