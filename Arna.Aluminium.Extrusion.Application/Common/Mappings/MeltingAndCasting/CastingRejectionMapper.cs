using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class CastingRejectionMapper
{
    public static CastingRejectionRecordDto ToDto(this Domain.Entities.Core.CastingRejection entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            CastingBatchId = entity.CastingBatchId,
            ReasonCodeId = entity.ReasonCodeId,
            RejectionWeight = entity.RejectionWeight,
            RejectionDate = entity.RejectionDate,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.CastingRejection entity, CastingRejectionRecordDto dto)
    {
        entity.CastingBatchId = dto.CastingBatchId;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.RejectionWeight = dto.RejectionWeight;
        entity.RejectionDate = dto.RejectionDate;
        entity.IsActive = dto.IsActive;
    }
}