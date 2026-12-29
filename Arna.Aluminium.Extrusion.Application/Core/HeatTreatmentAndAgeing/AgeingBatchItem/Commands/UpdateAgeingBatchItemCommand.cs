using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;

public record UpdateAgeingBatchItemCommand(AgeingBatchItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateAgeingBatchItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateAgeingBatchItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateAgeingBatchItemCommand request, CancellationToken ct)
    {
        var entity = await context.AgeingBatchItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("AgeingBatchItem record not found in your scope.");

        entity.AgeingBatchId = request.Dto.AgeingBatchId;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.ChargeQuantity = request.Dto.ChargeQuantity;
        entity.ChargeWeight = request.Dto.ChargeWeight;
        entity.TemperId = request.Dto.TemperId;
        entity.AgeingPlanItemId = request.Dto.AgeingPlanItemId;
        entity.UomId = request.Dto.UomId;
        entity.OutputQuantity = request.Dto.OutputQuantity;
        entity.OutputWeight = request.Dto.OutputWeight;
        entity.OutputWIPBatchId = request.Dto.OutputWIPBatchId;
        entity.ProductionRejectionId = request.Dto.ProductionRejectionId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingBatchItem updated successfully.");
    }
}