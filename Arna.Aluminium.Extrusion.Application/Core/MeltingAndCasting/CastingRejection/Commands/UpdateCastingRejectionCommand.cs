using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Commands;

public record UpdateCastingRejectionCommand(CastingRejectionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateCastingRejectionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateCastingRejectionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateCastingRejectionCommand request, CancellationToken ct)
    {
        var entity = await context.CastingRejection
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("CastingRejection record not found in your scope.");

        entity.CastingBatchId = request.Dto.CastingBatchId;
        entity.ReasonCodeId = request.Dto.ReasonCodeId;
        entity.RejectionWeight = request.Dto.RejectionWeight;
        entity.RejectionDate = request.Dto.RejectionDate;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "CastingRejection updated successfully.");
    }
}