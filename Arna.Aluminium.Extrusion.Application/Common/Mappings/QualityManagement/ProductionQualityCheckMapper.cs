using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class ProductionQualityCheckMapper
{
    public static ProductionQualityCheckRecordDto ToDto(this Domain.Entities.Core.ProductionQualityCheck entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            CheckNo = entity.CheckNo,
            SubjectType = entity.SubjectType,
            QualityPlanCheckpointId = entity.QualityPlanCheckpointId,
            ProductionBatchId = entity.ProductionBatchId,
            ProductionOperationId = entity.ProductionOperationId,
            WIPBatchId = entity.WIPBatchId,
            AgeingBatchItemId = entity.AgeingBatchItemId,
            SurfaceTreatmentOrderId = entity.SurfaceTreatmentOrderId,
            SurfaceTreatmentItemId = entity.SurfaceTreatmentItemId,
            ReworkResultId = entity.ReworkResultId,
            DieTrialId = entity.DieTrialId,
            InspectedQuantity = entity.InspectedQuantity,
            InspectedWeight = entity.InspectedWeight,
            UomId = entity.UomId,
            InspectorUserId = entity.InspectorUserId,
            CheckDate = entity.CheckDate,
            InspectedDate = entity.InspectedDate,
            OverallResult = entity.OverallResult,
            StatusId = entity.StatusId,
            IsConditionalApproval = entity.IsConditionalApproval,
            Remarks = entity.Remarks,
            RequestKey = entity.RequestKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.ProductionQualityCheck entity, ProductionQualityCheckRecordDto dto)
    {
        entity.CheckNo = dto.CheckNo;
        entity.SubjectType = dto.SubjectType;
        entity.QualityPlanCheckpointId = dto.QualityPlanCheckpointId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.WIPBatchId = dto.WIPBatchId;
        entity.AgeingBatchItemId = dto.AgeingBatchItemId;
        entity.SurfaceTreatmentOrderId = dto.SurfaceTreatmentOrderId;
        entity.SurfaceTreatmentItemId = dto.SurfaceTreatmentItemId;
        entity.ReworkResultId = dto.ReworkResultId;
        entity.DieTrialId = dto.DieTrialId;
        entity.InspectedQuantity = dto.InspectedQuantity;
        entity.InspectedWeight = dto.InspectedWeight;
        entity.UomId = dto.UomId;
        entity.InspectorUserId = dto.InspectorUserId;
        entity.CheckDate = dto.CheckDate;
        entity.InspectedDate = dto.InspectedDate;
        entity.OverallResult = dto.OverallResult;
        entity.StatusId = dto.StatusId;
        entity.IsConditionalApproval = dto.IsConditionalApproval;
        entity.Remarks = dto.Remarks;
        entity.RequestKey = dto.RequestKey;
        entity.IsActive = dto.IsActive;
    }
}