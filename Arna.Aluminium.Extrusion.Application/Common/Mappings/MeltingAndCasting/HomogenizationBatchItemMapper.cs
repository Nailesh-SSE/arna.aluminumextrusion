using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class HomogenizationBatchItemMapper
{
    public static HomogenizationBatchItemRecordDto ToDto(this Domain.Entities.Core.HomogenizationBatchItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            HomogenizationBatchId = entity.HomogenizationBatchId,
            CastingBatchId = entity.CastingBatchId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            WarehouseLocationId = entity.WarehouseLocationId,
            OutputWeight = entity.OutputWeight,
            LossWeight = entity.LossWeight,
            OutputLotId = entity.OutputLotId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.HomogenizationBatchItem entity, HomogenizationBatchItemRecordDto dto)
    {
        entity.HomogenizationBatchId = dto.HomogenizationBatchId;
        entity.CastingBatchId = dto.CastingBatchId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.WarehouseLocationId = dto.WarehouseLocationId;
        entity.OutputWeight = dto.OutputWeight;
        entity.LossWeight = dto.LossWeight;
        entity.OutputLotId = dto.OutputLotId;
        entity.IsActive = dto.IsActive;
    }
}