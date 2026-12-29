using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;

public record UpdateFinishedGoodsTransactionCommand(FinishedGoodsTransactionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateFinishedGoodsTransactionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateFinishedGoodsTransactionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateFinishedGoodsTransactionCommand request, CancellationToken ct)
    {
        var entity = await context.FinishedGoodsTransaction
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("FinishedGoodsTransaction record not found in your scope.");

        entity.BundleId = request.Dto.BundleId;
        entity.TransactionType = request.Dto.TransactionType;
        entity.FromLocationId = request.Dto.FromLocationId;
        entity.ToLocationId = request.Dto.ToLocationId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.TransactionDate = request.Dto.TransactionDate;
        entity.PerformedByUserId = request.Dto.PerformedByUserId;
        entity.WarehouseId = request.Dto.WarehouseId;
        entity.FinishedGoodsReceiptItemId = request.Dto.FinishedGoodsReceiptItemId;
        entity.ReversalOfTransactionId = request.Dto.ReversalOfTransactionId;
        entity.RequestKey = request.Dto.RequestKey;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "FinishedGoodsTransaction updated successfully.");
    }
}