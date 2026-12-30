using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;

public class UpdateMachineCommand : IRequest<Result>
{
    public UpdateMachineDto Dto { get; set; } = new();

    public UpdateMachineCommand() { }
    public UpdateMachineCommand(UpdateMachineDto dto) => Dto = dto;
}

public class UpdateMachineCommandHandler : IRequestHandler<UpdateMachineCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateMachineCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateMachineCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Machine
            .FirstOrDefaultAsync(m => m.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || m.BranchId == request.Dto.BranchId) && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Machine not found.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected plant does not belong to the selected branch.");

        var exists = await _context.Machine
            .AnyAsync(m => m.PlantId == request.Dto.PlantId &&
                           m.MachineCode.ToLower() == request.Dto.MachineCode.Trim().ToLower() &&
                           m.Id != request.Dto.Id &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Machine with this code already exists for the selected plant.");

        entity.BranchId = request.Dto.BranchId;
        entity.PlantId = request.Dto.PlantId;
        entity.MachineTypeId = request.Dto.MachineTypeId;
        entity.MachineCode = request.Dto.MachineCode.Trim().ToUpper();
        entity.MachineName = request.Dto.MachineName.Trim();
        entity.ImageUrl = request.Dto.ImageUrl;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Machine updated successfully.");
    }
}
