using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Commands;

public record UpdateMeltingObservationCommand(MeltingObservationRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateMeltingObservationCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateMeltingObservationCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateMeltingObservationCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingObservation
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingObservation record not found in your scope.");

        entity.MeltingBatchId = request.Dto.MeltingBatchId;
        entity.ObservationCode = request.Dto.ObservationCode;
        entity.ObservationValue = request.Dto.ObservationValue;
        entity.UomId = request.Dto.UomId;
        entity.ObservedAt = request.Dto.ObservedAt;
        entity.ObservedByUserId = request.Dto.ObservedByUserId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingObservation updated successfully.");
    }
}