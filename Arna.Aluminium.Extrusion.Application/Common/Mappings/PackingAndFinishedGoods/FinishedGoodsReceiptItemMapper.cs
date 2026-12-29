using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class FinishedGoodsReceiptItemMapper
{
    public static FinishedGoodsReceiptItemRecordDto ToDto(this Domain.Entities.Core.FinishedGoodsReceiptItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            FinishedGoodsReceiptId = entity.FinishedGoodsReceiptId,
            BundleId = entity.BundleId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            QualityReleaseId = entity.QualityReleaseId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.FinishedGoodsReceiptItem entity, FinishedGoodsReceiptItemRecordDto dto)
    {
        entity.FinishedGoodsReceiptId = dto.FinishedGoodsReceiptId;
        entity.BundleId = dto.BundleId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.QualityReleaseId = dto.QualityReleaseId;
        entity.IsActive = dto.IsActive;
    }
}