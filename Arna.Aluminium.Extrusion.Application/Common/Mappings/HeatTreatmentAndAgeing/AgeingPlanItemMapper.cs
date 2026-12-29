using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.HeatTreatmentAndAgeing;

public static class AgeingPlanItemMapper
{
    public static AgeingPlanItemRecordDto ToDto(this Domain.Entities.Core.AgeingPlanItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            AgeingPlanId = entity.AgeingPlanId,
            ProductionBatchId = entity.ProductionBatchId,
            TemperId = entity.TemperId,
            SourceWIPBatchId = entity.SourceWIPBatchId,
            PlannedQuantity = entity.PlannedQuantity,
            UomId = entity.UomId,
            PlannedWeight = entity.PlannedWeight,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.AgeingPlanItem entity, AgeingPlanItemRecordDto dto)
    {
        entity.AgeingPlanId = dto.AgeingPlanId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.TemperId = dto.TemperId;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.PlannedQuantity = dto.PlannedQuantity;
        entity.UomId = dto.UomId;
        entity.PlannedWeight = dto.PlannedWeight;
        entity.IsActive = dto.IsActive;
    }
}