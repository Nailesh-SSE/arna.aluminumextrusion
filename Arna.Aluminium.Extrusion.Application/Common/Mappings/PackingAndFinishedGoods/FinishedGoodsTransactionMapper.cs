using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class FinishedGoodsTransactionMapper
{
    public static FinishedGoodsTransactionRecordDto ToDto(this Domain.Entities.Core.FinishedGoodsTransaction entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BundleId = entity.BundleId,
            TransactionType = entity.TransactionType,
            FromLocationId = entity.FromLocationId,
            ToLocationId = entity.ToLocationId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            TransactionDate = entity.TransactionDate,
            PerformedByUserId = entity.PerformedByUserId,
            WarehouseId = entity.WarehouseId,
            FinishedGoodsReceiptItemId = entity.FinishedGoodsReceiptItemId,
            ReversalOfTransactionId = entity.ReversalOfTransactionId,
            RequestKey = entity.RequestKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.FinishedGoodsTransaction entity, FinishedGoodsTransactionRecordDto dto)
    {
        entity.BundleId = dto.BundleId;
        entity.TransactionType = dto.TransactionType;
        entity.FromLocationId = dto.FromLocationId;
        entity.ToLocationId = dto.ToLocationId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.TransactionDate = dto.TransactionDate;
        entity.PerformedByUserId = dto.PerformedByUserId;
        entity.WarehouseId = dto.WarehouseId;
        entity.FinishedGoodsReceiptItemId = dto.FinishedGoodsReceiptItemId;
        entity.ReversalOfTransactionId = dto.ReversalOfTransactionId;
        entity.RequestKey = dto.RequestKey;
        entity.IsActive = dto.IsActive;
    }
}