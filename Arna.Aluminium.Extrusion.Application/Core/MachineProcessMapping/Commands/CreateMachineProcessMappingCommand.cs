using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;

public class CreateMachineProcessMappingCommand : IRequest<Result<int>>
{
    public CreateMachineProcessMappingDto Dto { get; set; } = new();

    public CreateMachineProcessMappingCommand() { }
    public CreateMachineProcessMappingCommand(CreateMachineProcessMappingDto dto) => Dto = dto;
}

public class CreateMachineProcessMappingCommandHandler : IRequestHandler<CreateMachineProcessMappingCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateMachineProcessMappingCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateMachineProcessMappingCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.MachineProcessMapping
            .AnyAsync(m => m.MachineId == request.Dto.MachineId &&
                           m.ProcessId == request.Dto.ProcessId &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("This process mapping already exists for the selected machine.");

        if (request.Dto.IsDefaultProcess)
        {
            var existingDefault = await _context.MachineProcessMapping
                .Where(m => m.MachineId == request.Dto.MachineId && m.IsDefaultProcess && !m.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var mapping in existingDefault)
            {
                mapping.IsDefaultProcess = false;
            }
        }

        var entity = new Domain.Entities.Core.MachineProcessMapping
        {
            BranchId = request.Dto.BranchId,
            MachineId = request.Dto.MachineId,
            ProcessId = request.Dto.ProcessId,
            IsDefaultProcess = request.Dto.IsDefaultProcess,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.MachineProcessMapping.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Machine process capability mapped successfully.");
    }
}
