using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.SurfaceTreatmentAndFinishing;

public static class SurfaceTreatmentItemMapper
{
    public static SurfaceTreatmentItemRecordDto ToDto(this Domain.Entities.Core.SurfaceTreatmentItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            SurfaceTreatmentOrderId = entity.SurfaceTreatmentOrderId,
            ProductionBatchId = entity.ProductionBatchId,
            InputQuantity = entity.InputQuantity,
            InputWeight = entity.InputWeight,
            RequiredColourCode = entity.RequiredColourCode,
            OutputQuantity = entity.OutputQuantity,
            OutputWeight = entity.OutputWeight,
            SourceWIPBatchId = entity.SourceWIPBatchId,
            UomId = entity.UomId,
            OutputWIPBatchId = entity.OutputWIPBatchId,
            ProductionRejectionId = entity.ProductionRejectionId,
            CoatingWeight = entity.CoatingWeight,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.SurfaceTreatmentItem entity, SurfaceTreatmentItemRecordDto dto)
    {
        entity.SurfaceTreatmentOrderId = dto.SurfaceTreatmentOrderId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.InputQuantity = dto.InputQuantity;
        entity.InputWeight = dto.InputWeight;
        entity.RequiredColourCode = dto.RequiredColourCode;
        entity.OutputQuantity = dto.OutputQuantity;
        entity.OutputWeight = dto.OutputWeight;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.UomId = dto.UomId;
        entity.OutputWIPBatchId = dto.OutputWIPBatchId;
        entity.ProductionRejectionId = dto.ProductionRejectionId;
        entity.CoatingWeight = dto.CoatingWeight;
        entity.IsActive = dto.IsActive;
    }
}