using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityMeasurementMapper
{
    public static QualityMeasurementRecordDto ToDto(this Domain.Entities.Core.QualityMeasurement entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            QualityInspectionResultId = entity.QualityInspectionResultId,
            MeasurementPoint = entity.MeasurementPoint,
            ReadingSequence = entity.ReadingSequence,
            Value = entity.Value,
            MeasuredAt = entity.MeasuredAt,
            MeasuredByUserId = entity.MeasuredByUserId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityMeasurement entity, QualityMeasurementRecordDto dto)
    {
        entity.QualityInspectionResultId = dto.QualityInspectionResultId;
        entity.MeasurementPoint = dto.MeasurementPoint;
        entity.ReadingSequence = dto.ReadingSequence;
        entity.Value = dto.Value;
        entity.MeasuredAt = dto.MeasuredAt;
        entity.MeasuredByUserId = dto.MeasuredByUserId;
        entity.IsActive = dto.IsActive;
    }
}