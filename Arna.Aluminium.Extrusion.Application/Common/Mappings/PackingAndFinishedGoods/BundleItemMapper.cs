using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class BundleItemMapper
{
    public static BundleItemRecordDto ToDto(this Domain.Entities.Core.BundleItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BundleId = entity.BundleId,
            PieceNo = entity.PieceNo,
            LengthMm = entity.LengthMm,
            Weight = entity.Weight,
            QualityStatusId = entity.QualityStatusId,
            SourceWIPBatchId = entity.SourceWIPBatchId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.BundleItem entity, BundleItemRecordDto dto)
    {
        entity.BundleId = dto.BundleId;
        entity.PieceNo = dto.PieceNo;
        entity.LengthMm = dto.LengthMm;
        entity.Weight = dto.Weight;
        entity.QualityStatusId = dto.QualityStatusId;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.IsActive = dto.IsActive;
    }
}