using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;

public class UpdateStatusMasterCommand : IRequest<Result>
{
    public UpdateStatusMasterDto Dto { get; set; } = new();

    public UpdateStatusMasterCommand() { }
    public UpdateStatusMasterCommand(UpdateStatusMasterDto dto) => Dto = dto;
}

public class UpdateStatusMasterCommandHandler : IRequestHandler<UpdateStatusMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService? _statusLookupService;

    public UpdateStatusMasterCommandHandler(IApplicationDbContext context, IStatusLookupService? statusLookupService = null)
    {
        _context = context;
        _statusLookupService = statusLookupService;
    }

    public async Task<Result> Handle(UpdateStatusMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.StatusMaster
            .FirstOrDefaultAsync(s => s.Id == request.Dto.Id && !s.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Status not found.");

        int? targetBranchId = request.Dto.BranchId > 0 ? request.Dto.BranchId : null;
        var exists = await _context.StatusMaster
            .AnyAsync(s => s.BranchId == targetBranchId &&
                           s.StatusGroup.ToLower() == request.Dto.StatusGroup.Trim().ToLower() &&
                           s.StatusCode.ToLower() == request.Dto.StatusCode.Trim().ToLower() &&
                           s.Id != request.Dto.Id &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Status with this code already exists for this group and branch.");

        entity.BranchId = targetBranchId;
        entity.StatusCode = request.Dto.StatusCode.Trim().ToUpper();
        entity.StatusName = request.Dto.StatusName.Trim();
        entity.StatusGroup = request.Dto.StatusGroup.Trim().ToUpper();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        _statusLookupService?.InvalidateCache();
        return Result.Success("Status updated successfully.");
    }
}
