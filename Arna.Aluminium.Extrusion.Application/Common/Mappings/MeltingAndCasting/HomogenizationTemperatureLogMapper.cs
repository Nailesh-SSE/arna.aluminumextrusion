using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class HomogenizationTemperatureLogMapper
{
    public static HomogenizationTemperatureLogRecordDto ToDto(this Domain.Entities.Core.HomogenizationTemperatureLog entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            HomogenizationBatchId = entity.HomogenizationBatchId,
            RecordedAt = entity.RecordedAt,
            ZoneNo = entity.ZoneNo,
            Temperature = entity.Temperature,
            TargetTemperature = entity.TargetTemperature,
            RecordedByUserId = entity.RecordedByUserId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.HomogenizationTemperatureLog entity, HomogenizationTemperatureLogRecordDto dto)
    {
        entity.HomogenizationBatchId = dto.HomogenizationBatchId;
        entity.RecordedAt = dto.RecordedAt;
        entity.ZoneNo = dto.ZoneNo;
        entity.Temperature = dto.Temperature;
        entity.TargetTemperature = dto.TargetTemperature;
        entity.RecordedByUserId = dto.RecordedByUserId;
        entity.IsActive = dto.IsActive;
    }
}