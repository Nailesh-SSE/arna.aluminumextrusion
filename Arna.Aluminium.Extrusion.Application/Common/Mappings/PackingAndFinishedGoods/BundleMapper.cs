using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class BundleMapper
{
    public static BundleRecordDto ToDto(this Domain.Entities.Core.Bundle entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BundleNo = entity.BundleNo,
            PackingOrderId = entity.PackingOrderId,
            SalesOrderItemId = entity.SalesOrderItemId,
            ProductionBatchId = entity.ProductionBatchId,
            ItemId = entity.ItemId,
            PackingSpecificationId = entity.PackingSpecificationId,
            ProfileId = entity.ProfileId,
            CustomerId = entity.CustomerId,
            PackingTypeId = entity.PackingTypeId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            NetWeight = entity.NetWeight,
            GrossWeight = entity.GrossWeight,
            StatusId = entity.StatusId,
            BarcodeId = entity.BarcodeId,
            PackedByUserId = entity.PackedByUserId,
            PackedOn = entity.PackedOn,
            PackingOrderItemId = entity.PackingOrderItemId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.Bundle entity, BundleRecordDto dto)
    {
        entity.BundleNo = dto.BundleNo;
        entity.PackingOrderId = dto.PackingOrderId;
        entity.SalesOrderItemId = dto.SalesOrderItemId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.ItemId = dto.ItemId;
        entity.PackingSpecificationId = dto.PackingSpecificationId;
        entity.ProfileId = dto.ProfileId;
        entity.CustomerId = dto.CustomerId;
        entity.PackingTypeId = dto.PackingTypeId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.NetWeight = dto.NetWeight;
        entity.GrossWeight = dto.GrossWeight;
        entity.StatusId = dto.StatusId;
        entity.BarcodeId = dto.BarcodeId;
        entity.PackedByUserId = dto.PackedByUserId;
        entity.PackedOn = dto.PackedOn;
        entity.PackingOrderItemId = dto.PackingOrderItemId;
        entity.IsActive = dto.IsActive;
    }
}