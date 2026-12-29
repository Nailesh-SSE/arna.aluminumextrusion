using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityPlanMapper
{
    public static QualityPlanRecordDto ToDto(this Domain.Entities.Core.QualityPlan entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            QualityPlanCode = entity.QualityPlanCode,
            ProfileId = entity.ProfileId,
            CustomerId = entity.CustomerId,
            VersionNo = entity.VersionNo,
            EffectiveFrom = entity.EffectiveFrom,
            EffectiveTo = entity.EffectiveTo,
            StatusId = entity.StatusId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityPlan entity, QualityPlanRecordDto dto)
    {
        entity.QualityPlanCode = dto.QualityPlanCode;
        entity.ProfileId = dto.ProfileId;
        entity.CustomerId = dto.CustomerId;
        entity.VersionNo = dto.VersionNo;
        entity.EffectiveFrom = dto.EffectiveFrom;
        entity.EffectiveTo = dto.EffectiveTo;
        entity.StatusId = dto.StatusId;
        entity.IsActive = dto.IsActive;
    }
}