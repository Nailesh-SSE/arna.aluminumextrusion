using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Commands;

public record UpdateAgeingPlanItemCommand(AgeingPlanItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateAgeingPlanItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateAgeingPlanItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateAgeingPlanItemCommand request, CancellationToken ct)
    {
        var entity = await context.AgeingPlanItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("AgeingPlanItem record not found in your scope.");

        entity.AgeingPlanId = request.Dto.AgeingPlanId;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.TemperId = request.Dto.TemperId;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.PlannedQuantity = request.Dto.PlannedQuantity;
        entity.UomId = request.Dto.UomId;
        entity.PlannedWeight = request.Dto.PlannedWeight;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingPlanItem updated successfully.");
    }
}