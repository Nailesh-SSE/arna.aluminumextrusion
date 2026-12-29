using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityInspectionResultMapper
{
    public static QualityInspectionResultRecordDto ToDto(this Domain.Entities.Core.QualityInspectionResult entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            QualityCheckId = entity.QualityCheckId,
            TestCode = entity.TestCode,
            MeasuredValue = entity.MeasuredValue,
            TextValue = entity.TextValue,
            UomId = entity.UomId,
            LowerLimit = entity.LowerLimit,
            UpperLimit = entity.UpperLimit,
            ResultStatus = entity.ResultStatus,
            QualityParameterId = entity.QualityParameterId,
            QualityInspectionSampleId = entity.QualityInspectionSampleId,
            QualityPlanCheckpointParameterId = entity.QualityPlanCheckpointParameterId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityInspectionResult entity, QualityInspectionResultRecordDto dto)
    {
        entity.QualityCheckId = dto.QualityCheckId;
        entity.TestCode = dto.TestCode;
        entity.MeasuredValue = dto.MeasuredValue;
        entity.TextValue = dto.TextValue;
        entity.UomId = dto.UomId;
        entity.LowerLimit = dto.LowerLimit;
        entity.UpperLimit = dto.UpperLimit;
        entity.ResultStatus = dto.ResultStatus;
        entity.QualityParameterId = dto.QualityParameterId;
        entity.QualityInspectionSampleId = dto.QualityInspectionSampleId;
        entity.QualityPlanCheckpointParameterId = dto.QualityPlanCheckpointParameterId;
        entity.IsActive = dto.IsActive;
    }
}