using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;

public class UpdateReasonCodeCommand : IRequest<Result>
{
    public UpdateReasonCodeDto Dto { get; set; } = new();

    public UpdateReasonCodeCommand() { }
    public UpdateReasonCodeCommand(UpdateReasonCodeDto dto) => Dto = dto;
}

public class UpdateReasonCodeCommandHandler : IRequestHandler<UpdateReasonCodeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateReasonCodeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateReasonCodeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ReasonCode
            .FirstOrDefaultAsync(r => r.Id == request.Dto.Id && !r.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Reason Code not found.");

        var exists = await _context.ReasonCode
            .AnyAsync(r => r.BranchId == request.Dto.BranchId &&
                           r.ReasonType.ToLower() == request.Dto.ReasonType.Trim().ToLower() &&
                           r.Code.ToLower() == request.Dto.ReasonCode.Trim().ToLower() &&
                           r.Id != request.Dto.Id &&
                           !r.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Reason Code with this code already exists for this type and branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.PlantId = request.Dto.PlantId > 0 ? request.Dto.PlantId : null;
        entity.ReasonType = request.Dto.ReasonType.Trim().ToUpper();
        entity.Code = request.Dto.ReasonCode.Trim().ToUpper();
        entity.ReasonName = request.Dto.ReasonName.Trim();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Reason Code updated successfully.");
    }
}
