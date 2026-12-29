using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityPlanCheckpointParameterMapper
{
    public static QualityPlanCheckpointParameterRecordDto ToDto(this Domain.Entities.Core.QualityPlanCheckpointParameter entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            QualityPlanCheckpointId = entity.QualityPlanCheckpointId,
            QualityParameterId = entity.QualityParameterId,
            SequenceNo = entity.SequenceNo,
            LowerLimit = entity.LowerLimit,
            UpperLimit = entity.UpperLimit,
            TargetValue = entity.TargetValue,
            SpecificationText = entity.SpecificationText,
            SamplingQuantity = entity.SamplingQuantity,
            SamplingUomId = entity.SamplingUomId,
            IsMandatory = entity.IsMandatory,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityPlanCheckpointParameter entity, QualityPlanCheckpointParameterRecordDto dto)
    {
        entity.QualityPlanCheckpointId = dto.QualityPlanCheckpointId;
        entity.QualityParameterId = dto.QualityParameterId;
        entity.SequenceNo = dto.SequenceNo;
        entity.LowerLimit = dto.LowerLimit;
        entity.UpperLimit = dto.UpperLimit;
        entity.TargetValue = dto.TargetValue;
        entity.SpecificationText = dto.SpecificationText;
        entity.SamplingQuantity = dto.SamplingQuantity;
        entity.SamplingUomId = dto.SamplingUomId;
        entity.IsMandatory = dto.IsMandatory;
        entity.IsActive = dto.IsActive;
    }
}