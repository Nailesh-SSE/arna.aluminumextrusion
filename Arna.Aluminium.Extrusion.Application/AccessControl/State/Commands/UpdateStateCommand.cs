using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;

public class UpdateStateCommand : IRequest<Result>
{
    public UpdateStateDto Dto { get; set; } = new();

    public UpdateStateCommand() { }
    public UpdateStateCommand(UpdateStateDto dto) => Dto = dto;
}

public class UpdateStateCommandHandler : IRequestHandler<UpdateStateCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateStateCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateStateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.State.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("State not found.");

        int? targetBranchId = request.Dto.BranchId > 0 ? request.Dto.BranchId : null;
        var exists = await _context.State
            .AnyAsync(s => s.Id != request.Dto.Id &&
                           s.BranchId == targetBranchId &&
                           s.StateCode.ToLower() == request.Dto.StateCode.Trim().ToLower() &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("A State with this code already exists for the branch.");

        entity.BranchId = targetBranchId;
        if (!string.IsNullOrWhiteSpace(request.Dto.CountryCode))
        {
            entity.CountryCode = request.Dto.CountryCode.Trim().ToUpper();
        }
        entity.StateCode = request.Dto.StateCode.Trim();
        entity.StateName = request.Dto.StateName.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("State updated successfully.");
    }
}
