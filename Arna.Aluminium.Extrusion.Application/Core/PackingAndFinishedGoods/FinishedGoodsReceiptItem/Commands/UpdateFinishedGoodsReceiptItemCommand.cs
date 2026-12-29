using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;

public record UpdateFinishedGoodsReceiptItemCommand(FinishedGoodsReceiptItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateFinishedGoodsReceiptItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateFinishedGoodsReceiptItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateFinishedGoodsReceiptItemCommand request, CancellationToken ct)
    {
        var entity = await context.FinishedGoodsReceiptItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("FinishedGoodsReceiptItem record not found in your scope.");

        entity.FinishedGoodsReceiptId = request.Dto.FinishedGoodsReceiptId;
        entity.BundleId = request.Dto.BundleId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.QualityReleaseId = request.Dto.QualityReleaseId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "FinishedGoodsReceiptItem updated successfully.");
    }
}