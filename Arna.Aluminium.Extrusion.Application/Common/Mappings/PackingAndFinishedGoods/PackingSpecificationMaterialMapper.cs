using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingSpecificationMaterialMapper
{
    public static PackingSpecificationMaterialRecordDto ToDto(this Domain.Entities.Core.PackingSpecificationMaterial entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            PackingSpecificationId = entity.PackingSpecificationId,
            PackingMaterialId = entity.PackingMaterialId,
            SequenceNo = entity.SequenceNo,
            QuantityPerBundle = entity.QuantityPerBundle,
            UomId = entity.UomId,
            IsMandatory = entity.IsMandatory,
            MaterialInstruction = entity.MaterialInstruction,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingSpecificationMaterial entity, PackingSpecificationMaterialRecordDto dto)
    {
        entity.PackingSpecificationId = dto.PackingSpecificationId;
        entity.PackingMaterialId = dto.PackingMaterialId;
        entity.SequenceNo = dto.SequenceNo;
        entity.QuantityPerBundle = dto.QuantityPerBundle;
        entity.UomId = dto.UomId;
        entity.IsMandatory = dto.IsMandatory;
        entity.MaterialInstruction = dto.MaterialInstruction;
        entity.IsActive = dto.IsActive;
    }
}