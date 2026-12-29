using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityPlanCheckpointMapper
{
    public static QualityPlanCheckpointRecordDto ToDto(this Domain.Entities.Core.QualityPlanCheckpoint entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            QualityPlanId = entity.QualityPlanId,
            SequenceNo = entity.SequenceNo,
            ProcessId = entity.ProcessId,
            CheckpointCode = entity.CheckpointCode,
            CheckpointName = entity.CheckpointName,
            InspectionType = entity.InspectionType,
            IsMandatory = entity.IsMandatory,
            SamplingMethod = entity.SamplingMethod,
            Description = entity.Description,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityPlanCheckpoint entity, QualityPlanCheckpointRecordDto dto)
    {
        entity.QualityPlanId = dto.QualityPlanId;
        entity.SequenceNo = dto.SequenceNo;
        entity.ProcessId = dto.ProcessId;
        entity.CheckpointCode = dto.CheckpointCode;
        entity.CheckpointName = dto.CheckpointName;
        entity.InspectionType = dto.InspectionType;
        entity.IsMandatory = dto.IsMandatory;
        entity.SamplingMethod = dto.SamplingMethod;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
    }
}