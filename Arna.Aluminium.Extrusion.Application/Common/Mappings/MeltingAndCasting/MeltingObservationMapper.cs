using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class MeltingObservationMapper
{
    public static MeltingObservationRecordDto ToDto(this Domain.Entities.Core.MeltingObservation entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            MeltingBatchId = entity.MeltingBatchId,
            ObservationCode = entity.ObservationCode,
            ObservationValue = entity.ObservationValue,
            UomId = entity.UomId,
            ObservedAt = entity.ObservedAt,
            ObservedByUserId = entity.ObservedByUserId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.MeltingObservation entity, MeltingObservationRecordDto dto)
    {
        entity.MeltingBatchId = dto.MeltingBatchId;
        entity.ObservationCode = dto.ObservationCode;
        entity.ObservationValue = dto.ObservationValue;
        entity.UomId = dto.UomId;
        entity.ObservedAt = dto.ObservedAt;
        entity.ObservedByUserId = dto.ObservedByUserId;
        entity.IsActive = dto.IsActive;
    }
}