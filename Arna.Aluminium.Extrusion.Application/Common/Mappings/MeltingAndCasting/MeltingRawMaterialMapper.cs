using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class MeltingRawMaterialMapper
{
    public static MeltingRawMaterialRecordDto ToDto(this Domain.Entities.Core.MeltingRawMaterial entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            MeltingBatchId = entity.MeltingBatchId,
            ItemId = entity.ItemId,
            RawMaterialLotId = entity.RawMaterialLotId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            ScrapRecoveryId = entity.ScrapRecoveryId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.MeltingRawMaterial entity, MeltingRawMaterialRecordDto dto)
    {
        entity.MeltingBatchId = dto.MeltingBatchId;
        entity.ItemId = dto.ItemId;
        entity.RawMaterialLotId = dto.RawMaterialLotId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.ScrapRecoveryId = dto.ScrapRecoveryId;
        entity.IsActive = dto.IsActive;
    }
}