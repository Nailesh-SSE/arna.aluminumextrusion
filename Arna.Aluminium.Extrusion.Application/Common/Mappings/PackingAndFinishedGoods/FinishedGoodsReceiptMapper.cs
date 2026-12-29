using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class FinishedGoodsReceiptMapper
{
    public static FinishedGoodsReceiptRecordDto ToDto(this Domain.Entities.Core.FinishedGoodsReceipt entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ReceiptNo = entity.ReceiptNo,
            ProductionOrderId = entity.ProductionOrderId,
            WarehouseLocationId = entity.WarehouseLocationId,
            ReceiptDateTime = entity.ReceiptDateTime,
            StatusId = entity.StatusId,
            ReceiptByUserId = entity.ReceiptByUserId,
            WarehouseId = entity.WarehouseId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.FinishedGoodsReceipt entity, FinishedGoodsReceiptRecordDto dto)
    {
        entity.ReceiptNo = dto.ReceiptNo;
        entity.ProductionOrderId = dto.ProductionOrderId;
        entity.WarehouseLocationId = dto.WarehouseLocationId;
        entity.ReceiptDateTime = dto.ReceiptDateTime;
        entity.StatusId = dto.StatusId;
        entity.ReceiptByUserId = dto.ReceiptByUserId;
        entity.WarehouseId = dto.WarehouseId;
        entity.IsActive = dto.IsActive;
    }
}