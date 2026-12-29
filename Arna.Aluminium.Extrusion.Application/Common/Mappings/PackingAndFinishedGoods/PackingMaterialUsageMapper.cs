using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingMaterialUsageMapper
{
    public static PackingMaterialUsageRecordDto ToDto(this Domain.Entities.Core.PackingMaterialUsage entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BundleId = entity.BundleId,
            PackingMaterialId = entity.PackingMaterialId,
            StockBalanceId = entity.StockBalanceId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            RequestKey = entity.RequestKey,
            ReversalOfUsageId = entity.ReversalOfUsageId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingMaterialUsage entity, PackingMaterialUsageRecordDto dto)
    {
        entity.BundleId = dto.BundleId;
        entity.PackingMaterialId = dto.PackingMaterialId;
        entity.StockBalanceId = dto.StockBalanceId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.RequestKey = dto.RequestKey;
        entity.ReversalOfUsageId = dto.ReversalOfUsageId;
        entity.IsActive = dto.IsActive;
    }
}