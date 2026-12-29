using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityReleaseMapper
{
    public static QualityReleaseRecordDto ToDto(this Domain.Entities.Core.QualityRelease entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ProductionBatchId = entity.ProductionBatchId,
            ReleaseNo = entity.ReleaseNo,
            ReleaseDate = entity.ReleaseDate,
            ReleasedByUserId = entity.ReleasedByUserId,
            ReleasedQuantity = entity.ReleasedQuantity,
            ReleasedWeight = entity.ReleasedWeight,
            StatusId = entity.StatusId,
            QualityCheckId = entity.QualityCheckId,
            WIPBatchId = entity.WIPBatchId,
            UomId = entity.UomId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityRelease entity, QualityReleaseRecordDto dto)
    {
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.ReleaseNo = dto.ReleaseNo;
        entity.ReleaseDate = dto.ReleaseDate;
        entity.ReleasedByUserId = dto.ReleasedByUserId;
        entity.ReleasedQuantity = dto.ReleasedQuantity;
        entity.ReleasedWeight = dto.ReleasedWeight;
        entity.StatusId = dto.StatusId;
        entity.QualityCheckId = dto.QualityCheckId;
        entity.WIPBatchId = dto.WIPBatchId;
        entity.UomId = dto.UomId;
        entity.IsActive = dto.IsActive;
    }
}