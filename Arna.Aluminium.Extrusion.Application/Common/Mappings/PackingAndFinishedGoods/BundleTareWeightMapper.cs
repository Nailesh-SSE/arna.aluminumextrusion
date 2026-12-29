using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class BundleTareWeightMapper
{
    public static BundleTareWeightRecordDto ToDto(this Domain.Entities.Core.BundleTareWeight entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BundleId = entity.BundleId,
            PackingMaterialId = entity.PackingMaterialId,
            Weight = entity.Weight,
            UomId = entity.UomId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.BundleTareWeight entity, BundleTareWeightRecordDto dto)
    {
        entity.BundleId = dto.BundleId;
        entity.PackingMaterialId = dto.PackingMaterialId;
        entity.Weight = dto.Weight;
        entity.UomId = dto.UomId;
        entity.IsActive = dto.IsActive;
    }
}