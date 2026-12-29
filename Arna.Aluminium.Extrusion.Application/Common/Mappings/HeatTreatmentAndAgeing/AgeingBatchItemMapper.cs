using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.HeatTreatmentAndAgeing;

public static class AgeingBatchItemMapper
{
    public static AgeingBatchItemRecordDto ToDto(this Domain.Entities.Core.AgeingBatchItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            AgeingBatchId = entity.AgeingBatchId,
            ProductionBatchId = entity.ProductionBatchId,
            SourceWIPBatchId = entity.SourceWIPBatchId,
            ChargeQuantity = entity.ChargeQuantity,
            ChargeWeight = entity.ChargeWeight,
            TemperId = entity.TemperId,
            AgeingPlanItemId = entity.AgeingPlanItemId,
            UomId = entity.UomId,
            OutputQuantity = entity.OutputQuantity,
            OutputWeight = entity.OutputWeight,
            OutputWIPBatchId = entity.OutputWIPBatchId,
            ProductionRejectionId = entity.ProductionRejectionId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.AgeingBatchItem entity, AgeingBatchItemRecordDto dto)
    {
        entity.AgeingBatchId = dto.AgeingBatchId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.ChargeQuantity = dto.ChargeQuantity;
        entity.ChargeWeight = dto.ChargeWeight;
        entity.TemperId = dto.TemperId;
        entity.AgeingPlanItemId = dto.AgeingPlanItemId;
        entity.UomId = dto.UomId;
        entity.OutputQuantity = dto.OutputQuantity;
        entity.OutputWeight = dto.OutputWeight;
        entity.OutputWIPBatchId = dto.OutputWIPBatchId;
        entity.ProductionRejectionId = dto.ProductionRejectionId;
        entity.IsActive = dto.IsActive;
    }
}