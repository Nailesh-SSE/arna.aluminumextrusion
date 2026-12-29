using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class MeltingChemicalCompositionMapper
{
    public static MeltingChemicalCompositionRecordDto ToDto(this Domain.Entities.Core.MeltingChemicalComposition entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            MeltingBatchId = entity.MeltingBatchId,
            SampleNo = entity.SampleNo,
            ChemicalKey = entity.ChemicalKey,
            ChemicalValue = entity.ChemicalValue,
            UomId = entity.UomId,
            LowerLimit = entity.LowerLimit,
            UpperLimit = entity.UpperLimit,
            IsWithinSpecification = entity.IsWithinSpecification,
            TestedByUserId = entity.TestedByUserId,
            TestedOn = entity.TestedOn,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.MeltingChemicalComposition entity, MeltingChemicalCompositionRecordDto dto)
    {
        entity.MeltingBatchId = dto.MeltingBatchId;
        entity.SampleNo = dto.SampleNo;
        entity.ChemicalKey = dto.ChemicalKey;
        entity.ChemicalValue = dto.ChemicalValue;
        entity.UomId = dto.UomId;
        entity.LowerLimit = dto.LowerLimit;
        entity.UpperLimit = dto.UpperLimit;
        entity.IsWithinSpecification = dto.IsWithinSpecification;
        entity.TestedByUserId = dto.TestedByUserId;
        entity.TestedOn = dto.TestedOn;
        entity.IsActive = dto.IsActive;
    }
}