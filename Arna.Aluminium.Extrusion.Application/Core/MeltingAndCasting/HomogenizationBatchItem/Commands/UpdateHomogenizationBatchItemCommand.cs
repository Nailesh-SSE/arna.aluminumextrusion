using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Commands;

public record UpdateHomogenizationBatchItemCommand(HomogenizationBatchItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateHomogenizationBatchItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateHomogenizationBatchItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateHomogenizationBatchItemCommand request, CancellationToken ct)
    {
        var entity = await context.HomogenizationBatchItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("HomogenizationBatchItem record not found in your scope.");

        entity.HomogenizationBatchId = request.Dto.HomogenizationBatchId;
        entity.CastingBatchId = request.Dto.CastingBatchId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.WarehouseLocationId = request.Dto.WarehouseLocationId;
        entity.OutputWeight = request.Dto.OutputWeight;
        entity.LossWeight = request.Dto.LossWeight;
        entity.OutputLotId = request.Dto.OutputLotId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "HomogenizationBatchItem updated successfully.");
    }
}