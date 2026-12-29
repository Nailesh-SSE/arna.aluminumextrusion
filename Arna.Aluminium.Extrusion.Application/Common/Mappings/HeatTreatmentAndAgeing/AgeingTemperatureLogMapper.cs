using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.HeatTreatmentAndAgeing;

public static class AgeingTemperatureLogMapper
{
    public static AgeingTemperatureLogRecordDto ToDto(this Domain.Entities.Core.AgeingTemperatureLog entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            AgeingBatchId = entity.AgeingBatchId,
            RecordedAt = entity.RecordedAt,
            ZoneNo = entity.ZoneNo,
            Temperature = entity.Temperature,
            TargetTemperature = entity.TargetTemperature,
            RecordedByUserId = entity.RecordedByUserId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.AgeingTemperatureLog entity, AgeingTemperatureLogRecordDto dto)
    {
        entity.AgeingBatchId = dto.AgeingBatchId;
        entity.RecordedAt = dto.RecordedAt;
        entity.ZoneNo = dto.ZoneNo;
        entity.Temperature = dto.Temperature;
        entity.TargetTemperature = dto.TargetTemperature;
        entity.RecordedByUserId = dto.RecordedByUserId;
        entity.IsActive = dto.IsActive;
    }
}