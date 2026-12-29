using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;

public record UpdateFinishedGoodsReceiptCommand(FinishedGoodsReceiptRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateFinishedGoodsReceiptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateFinishedGoodsReceiptCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateFinishedGoodsReceiptCommand request, CancellationToken ct)
    {
        var entity = await context.FinishedGoodsReceipt
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("FinishedGoodsReceipt record not found in your scope.");

        entity.ReceiptNo = request.Dto.ReceiptNo;
        entity.ProductionOrderId = request.Dto.ProductionOrderId;
        entity.WarehouseLocationId = request.Dto.WarehouseLocationId;
        entity.ReceiptDateTime = request.Dto.ReceiptDateTime;
        entity.StatusId = request.Dto.StatusId;
        entity.ReceiptByUserId = request.Dto.ReceiptByUserId;
        entity.WarehouseId = request.Dto.WarehouseId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "FinishedGoodsReceipt updated successfully.");
    }
}