using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingTypeMaterialMapper
{
    public static PackingTypeMaterialRecordDto ToDto(this Domain.Entities.Core.PackingTypeMaterial entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            PackingTypeId = entity.PackingTypeId,
            PackingMaterialId = entity.PackingMaterialId,
            SequenceNo = entity.SequenceNo,
            StandardQuantity = entity.StandardQuantity,
            UomId = entity.UomId,
            IsMandatory = entity.IsMandatory,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingTypeMaterial entity, PackingTypeMaterialRecordDto dto)
    {
        entity.PackingTypeId = dto.PackingTypeId;
        entity.PackingMaterialId = dto.PackingMaterialId;
        entity.SequenceNo = dto.SequenceNo;
        entity.StandardQuantity = dto.StandardQuantity;
        entity.UomId = dto.UomId;
        entity.IsMandatory = dto.IsMandatory;
        entity.IsActive = dto.IsActive;
    }
}