using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;

public class CreateMachineTypeCommand : IRequest<Result<int>>
{
    public CreateMachineTypeDto Dto { get; set; } = new();

    public CreateMachineTypeCommand() { }
    public CreateMachineTypeCommand(CreateMachineTypeDto dto) => Dto = dto;
}

public class CreateMachineTypeCommandHandler : IRequestHandler<CreateMachineTypeCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateMachineTypeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateMachineTypeCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.MachineType
            .AnyAsync(m => m.BranchId == request.Dto.BranchId &&
                           m.MachineTypeCode.ToLower() == request.Dto.MachineTypeCode.Trim().ToLower() &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Machine Type with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.MachineType
        {
            BranchId = request.Dto.BranchId,
            MachineTypeCode = request.Dto.MachineTypeCode.Trim().ToUpper(),
            MachineTypeName = request.Dto.MachineTypeName.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.MachineType.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Machine Type created successfully.");
    }
}
