using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Bundle.Commands;

public record UpdateBundleCommand(BundleRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateBundleCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBundleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateBundleCommand request, CancellationToken ct)
    {
        var entity = await context.Bundle
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("Bundle record not found in your scope.");

        entity.BundleNo = request.Dto.BundleNo;
        entity.PackingOrderId = request.Dto.PackingOrderId;
        entity.SalesOrderItemId = request.Dto.SalesOrderItemId;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.ItemId = request.Dto.ItemId;
        entity.PackingSpecificationId = request.Dto.PackingSpecificationId;
        entity.ProfileId = request.Dto.ProfileId;
        entity.CustomerId = request.Dto.CustomerId;
        entity.PackingTypeId = request.Dto.PackingTypeId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.NetWeight = request.Dto.NetWeight;
        entity.GrossWeight = request.Dto.GrossWeight;
        entity.StatusId = request.Dto.StatusId;
        entity.BarcodeId = request.Dto.BarcodeId;
        entity.PackedByUserId = request.Dto.PackedByUserId;
        entity.PackedOn = request.Dto.PackedOn;
        entity.PackingOrderItemId = request.Dto.PackingOrderItemId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "Bundle updated successfully.");
    }
}