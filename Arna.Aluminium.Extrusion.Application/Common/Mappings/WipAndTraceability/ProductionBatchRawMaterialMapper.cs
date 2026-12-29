using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class ProductionBatchRawMaterialMapper
{
    public static ProductionBatchRawMaterialRecordDto ToDto(this Domain.Entities.Core.ProductionBatchRawMaterial entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ProductionBatchId = entity.ProductionBatchId,
            RawMaterialLotId = entity.RawMaterialLotId,
            BilletHeatingChargeItemId = entity.BilletHeatingChargeItemId,
            MaterialIssueItemId = entity.MaterialIssueItemId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            ExtrusionRunItemId = entity.ExtrusionRunItemId,
            ConsumptionDateTime = entity.ConsumptionDateTime,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.ProductionBatchRawMaterial entity, ProductionBatchRawMaterialRecordDto dto)
    {
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.RawMaterialLotId = dto.RawMaterialLotId;
        entity.BilletHeatingChargeItemId = dto.BilletHeatingChargeItemId;
        entity.MaterialIssueItemId = dto.MaterialIssueItemId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.ExtrusionRunItemId = dto.ExtrusionRunItemId;
        entity.ConsumptionDateTime = dto.ConsumptionDateTime;
        entity.IsActive = dto.IsActive;
    }
}