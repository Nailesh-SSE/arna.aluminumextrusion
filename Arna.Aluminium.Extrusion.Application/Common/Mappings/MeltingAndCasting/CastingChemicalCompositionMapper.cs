using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class CastingChemicalCompositionMapper
{
    public static CastingChemicalCompositionRecordDto ToDto(this Domain.Entities.Core.CastingChemicalComposition entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            CastingBatchId = entity.CastingBatchId,
            SampleNo = entity.SampleNo,
            ChemicalKey = entity.ChemicalKey,
            ChemicalValue = entity.ChemicalValue,
            IsWithinSpecification = entity.IsWithinSpecification,
            UomId = entity.UomId,
            LowerLimit = entity.LowerLimit,
            UpperLimit = entity.UpperLimit,
            TestedByUserId = entity.TestedByUserId,
            TestedOn = entity.TestedOn,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.CastingChemicalComposition entity, CastingChemicalCompositionRecordDto dto)
    {
        entity.CastingBatchId = dto.CastingBatchId;
        entity.SampleNo = dto.SampleNo;
        entity.ChemicalKey = dto.ChemicalKey;
        entity.ChemicalValue = dto.ChemicalValue;
        entity.IsWithinSpecification = dto.IsWithinSpecification;
        entity.UomId = dto.UomId;
        entity.LowerLimit = dto.LowerLimit;
        entity.UpperLimit = dto.UpperLimit;
        entity.TestedByUserId = dto.TestedByUserId;
        entity.TestedOn = dto.TestedOn;
        entity.IsActive = dto.IsActive;
    }
}