using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Commands;

public record UpdatePackingOrderItemCommand(PackingOrderItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingOrderItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingOrderItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingOrderItemCommand request, CancellationToken ct)
    {
        var entity = await context.PackingOrderItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingOrderItem record not found in your scope.");

        entity.PackingOrderId = request.Dto.PackingOrderId;
        entity.LineNo = request.Dto.LineNo;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.ItemId = request.Dto.ItemId;
        entity.PackingTypeId = request.Dto.PackingTypeId;
        entity.RequiredQuantity = request.Dto.RequiredQuantity;
        entity.PackingSpecificationId = request.Dto.PackingSpecificationId;
        entity.RequiredLengthMm = request.Dto.RequiredLengthMm;
        entity.StatusId = request.Dto.StatusId;
        entity.CustomerSpecification = request.Dto.CustomerSpecification;
        entity.QualityReleaseId = request.Dto.QualityReleaseId;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.UomId = request.Dto.UomId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingOrderItem updated successfully.");
    }
}