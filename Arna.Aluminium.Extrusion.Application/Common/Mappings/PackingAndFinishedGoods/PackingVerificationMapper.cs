using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingVerificationMapper
{
    public static PackingVerificationRecordDto ToDto(this Domain.Entities.Core.PackingVerification entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BundleId = entity.BundleId,
            VerifiedByUserId = entity.VerifiedByUserId,
            VerifiedOn = entity.VerifiedOn,
            ResultStatus = entity.ResultStatus,
            VerifiedQuantity = entity.VerifiedQuantity,
            VerifiedWeight = entity.VerifiedWeight,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingVerification entity, PackingVerificationRecordDto dto)
    {
        entity.BundleId = dto.BundleId;
        entity.VerifiedByUserId = dto.VerifiedByUserId;
        entity.VerifiedOn = dto.VerifiedOn;
        entity.ResultStatus = dto.ResultStatus;
        entity.VerifiedQuantity = dto.VerifiedQuantity;
        entity.VerifiedWeight = dto.VerifiedWeight;
        entity.IsActive = dto.IsActive;
    }
}