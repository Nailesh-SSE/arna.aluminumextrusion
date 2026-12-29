using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;

public class UpdateMachineTypeCommand : IRequest<Result>
{
    public UpdateMachineTypeDto Dto { get; set; } = new();

    public UpdateMachineTypeCommand() { }
    public UpdateMachineTypeCommand(UpdateMachineTypeDto dto) => Dto = dto;
}

public class UpdateMachineTypeCommandHandler : IRequestHandler<UpdateMachineTypeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateMachineTypeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateMachineTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MachineType
            .FirstOrDefaultAsync(m => m.Id == request.Dto.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Machine Type not found.");

        var exists = await _context.MachineType
            .AnyAsync(m => m.BranchId == request.Dto.BranchId &&
                           m.MachineTypeCode.ToLower() == request.Dto.MachineTypeCode.Trim().ToLower() &&
                           m.Id != request.Dto.Id &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Machine Type with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.MachineTypeCode = request.Dto.MachineTypeCode.Trim().ToUpper();
        entity.MachineTypeName = request.Dto.MachineTypeName.Trim();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Machine Type updated successfully.");
    }
}
