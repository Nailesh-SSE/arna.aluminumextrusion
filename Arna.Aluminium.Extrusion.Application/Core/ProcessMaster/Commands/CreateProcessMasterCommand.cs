using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;

public class CreateProcessMasterCommand : IRequest<Result<int>>
{
    public CreateProcessMasterDto Dto { get; set; } = new();

    public CreateProcessMasterCommand() { }
    public CreateProcessMasterCommand(CreateProcessMasterDto dto) => Dto = dto;
}

public class CreateProcessMasterCommandHandler : IRequestHandler<CreateProcessMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateProcessMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProcessMasterCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.ProcessMaster
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.ProcessCode.ToLower() == request.Dto.ProcessCode.Trim().ToLower() &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Process with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.ProcessMaster
        {
            BranchId = request.Dto.BranchId,
            ProcessCode = request.Dto.ProcessCode.Trim().ToUpper(),
            ProcessName = request.Dto.ProcessName.Trim(),
            ProcessCategory = request.Dto.ProcessCategory.Trim().ToUpper(),
            Description = request.Dto.Description?.Trim(),
            IsQualityRelevant = request.Dto.IsQualityRelevant,
            IsWipStage = request.Dto.IsWipStage,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.ProcessMaster.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Process created successfully.");
    }
}
