using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;

public record UpdateProductionBatchRawMaterialCommand(ProductionBatchRawMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateProductionBatchRawMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateProductionBatchRawMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateProductionBatchRawMaterialCommand request, CancellationToken ct)
    {
        var entity = await context.ProductionBatchRawMaterial
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("ProductionBatchRawMaterial record not found in your scope.");

        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.RawMaterialLotId = request.Dto.RawMaterialLotId;
        entity.BilletHeatingChargeItemId = request.Dto.BilletHeatingChargeItemId;
        entity.MaterialIssueItemId = request.Dto.MaterialIssueItemId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.ExtrusionRunItemId = request.Dto.ExtrusionRunItemId;
        entity.ConsumptionDateTime = request.Dto.ConsumptionDateTime;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ProductionBatchRawMaterial updated successfully.");
    }
}