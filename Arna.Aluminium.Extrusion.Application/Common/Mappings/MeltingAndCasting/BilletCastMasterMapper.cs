using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class BilletCastMasterMapper
{
    public static BilletCastMasterRecordDto ToDto(this Domain.Entities.Core.BilletCastMaster entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BilletCode = entity.BilletCode,
            AlloyId = entity.AlloyId,
            DiameterMm = entity.DiameterMm,
            StandardLengthMm = entity.StandardLengthMm,
            Description = entity.Description,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.BilletCastMaster entity, BilletCastMasterRecordDto dto)
    {
        entity.BilletCode = dto.BilletCode;
        entity.AlloyId = dto.AlloyId;
        entity.DiameterMm = dto.DiameterMm;
        entity.StandardLengthMm = dto.StandardLengthMm;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
    }
}