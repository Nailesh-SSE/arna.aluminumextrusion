using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class MeltingOutputMapper
{
    public static MeltingOutputRecordDto ToDto(this Domain.Entities.Core.MeltingOutput entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            MeltingBatchId = entity.MeltingBatchId,
            OutputType = entity.OutputType,
            CastingBatchId = entity.CastingBatchId,
            ItemId = entity.ItemId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            OutputDateTime = entity.OutputDateTime,
            ReasonCodeId = entity.ReasonCodeId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.MeltingOutput entity, MeltingOutputRecordDto dto)
    {
        entity.MeltingBatchId = dto.MeltingBatchId;
        entity.OutputType = dto.OutputType;
        entity.CastingBatchId = dto.CastingBatchId;
        entity.ItemId = dto.ItemId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.OutputDateTime = dto.OutputDateTime;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.IsActive = dto.IsActive;
    }
}