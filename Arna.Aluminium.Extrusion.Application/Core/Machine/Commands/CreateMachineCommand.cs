using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;

public class CreateMachineCommand : IRequest<Result<int>>
{
    public CreateMachineDto Dto { get; set; } = new();

    public CreateMachineCommand() { }
    public CreateMachineCommand(CreateMachineDto dto) => Dto = dto;
}

public class CreateMachineCommandHandler : IRequestHandler<CreateMachineCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateMachineCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateMachineCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var exists = await _context.Machine
            .AnyAsync(m => m.PlantId == request.Dto.PlantId &&
                           m.MachineCode.ToLower() == request.Dto.MachineCode.Trim().ToLower() &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Machine with this code already exists for the selected plant.");

        var entity = new Domain.Entities.Core.Machine
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            MachineTypeId = request.Dto.MachineTypeId,
            MachineCode = request.Dto.MachineCode.Trim().ToUpper(),
            MachineName = request.Dto.MachineName.Trim(),
            ImageUrl = request.Dto.ImageUrl,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Machine.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Machine created successfully.");
    }
}
