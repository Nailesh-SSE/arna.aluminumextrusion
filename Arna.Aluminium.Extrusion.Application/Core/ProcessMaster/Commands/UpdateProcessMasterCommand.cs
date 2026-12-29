using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;

public class UpdateProcessMasterCommand : IRequest<Result>
{
    public UpdateProcessMasterDto Dto { get; set; } = new();

    public UpdateProcessMasterCommand() { }
    public UpdateProcessMasterCommand(UpdateProcessMasterDto dto) => Dto = dto;
}

public class UpdateProcessMasterCommandHandler : IRequestHandler<UpdateProcessMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProcessMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProcessMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProcessMaster
            .FirstOrDefaultAsync(p => p.Id == request.Dto.Id && !p.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Process not found.");

        var exists = await _context.ProcessMaster
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.ProcessCode.ToLower() == request.Dto.ProcessCode.Trim().ToLower() &&
                           p.Id != request.Dto.Id &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Process with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.ProcessCode = request.Dto.ProcessCode.Trim().ToUpper();
        entity.ProcessName = request.Dto.ProcessName.Trim();
        entity.ProcessCategory = request.Dto.ProcessCategory.Trim().ToUpper();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsQualityRelevant = request.Dto.IsQualityRelevant;
        entity.IsWipStage = request.Dto.IsWipStage;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Process updated successfully.");
    }
}
