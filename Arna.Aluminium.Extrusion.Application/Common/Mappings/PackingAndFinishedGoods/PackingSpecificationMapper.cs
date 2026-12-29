using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingSpecificationMapper
{
    public static PackingSpecificationRecordDto ToDto(this Domain.Entities.Core.PackingSpecification entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            PackingSpecificationCode = entity.PackingSpecificationCode,
            PackingSpecificationName = entity.PackingSpecificationName,
            CustomerId = entity.CustomerId,
            ItemId = entity.ItemId,
            ProfileId = entity.ProfileId,
            PackingTypeId = entity.PackingTypeId,
            PackingBasis = entity.PackingBasis,
            BundleQuantity = entity.BundleQuantity,
            BundleQuantityUomId = entity.BundleQuantityUomId,
            LabelRequired = entity.LabelRequired,
            LabelInstruction = entity.LabelInstruction,
            SpecialInstruction = entity.SpecialInstruction,
            EffectiveFrom = entity.EffectiveFrom,
            EffectiveTo = entity.EffectiveTo,
            IsDefault = entity.IsDefault,
            StatusId = entity.StatusId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingSpecification entity, PackingSpecificationRecordDto dto)
    {
        entity.PackingSpecificationCode = dto.PackingSpecificationCode;
        entity.PackingSpecificationName = dto.PackingSpecificationName;
        entity.CustomerId = dto.CustomerId;
        entity.ItemId = dto.ItemId;
        entity.ProfileId = dto.ProfileId;
        entity.PackingTypeId = dto.PackingTypeId;
        entity.PackingBasis = dto.PackingBasis;
        entity.BundleQuantity = dto.BundleQuantity;
        entity.BundleQuantityUomId = dto.BundleQuantityUomId;
        entity.LabelRequired = dto.LabelRequired;
        entity.LabelInstruction = dto.LabelInstruction;
        entity.SpecialInstruction = dto.SpecialInstruction;
        entity.EffectiveFrom = dto.EffectiveFrom;
        entity.EffectiveTo = dto.EffectiveTo;
        entity.IsDefault = dto.IsDefault;
        entity.StatusId = dto.StatusId;
        entity.IsActive = dto.IsActive;
    }
}