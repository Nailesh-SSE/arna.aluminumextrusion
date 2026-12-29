using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingOrderItemMapper
{
    public static PackingOrderItemRecordDto ToDto(this Domain.Entities.Core.PackingOrderItem entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            PackingOrderId = entity.PackingOrderId,
            LineNo = entity.LineNo,
            ProductionBatchId = entity.ProductionBatchId,
            ItemId = entity.ItemId,
            PackingTypeId = entity.PackingTypeId,
            RequiredQuantity = entity.RequiredQuantity,
            PackingSpecificationId = entity.PackingSpecificationId,
            RequiredLengthMm = entity.RequiredLengthMm,
            StatusId = entity.StatusId,
            CustomerSpecification = entity.CustomerSpecification,
            QualityReleaseId = entity.QualityReleaseId,
            SourceWIPBatchId = entity.SourceWIPBatchId,
            UomId = entity.UomId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingOrderItem entity, PackingOrderItemRecordDto dto)
    {
        entity.PackingOrderId = dto.PackingOrderId;
        entity.LineNo = dto.LineNo;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.ItemId = dto.ItemId;
        entity.PackingTypeId = dto.PackingTypeId;
        entity.RequiredQuantity = dto.RequiredQuantity;
        entity.PackingSpecificationId = dto.PackingSpecificationId;
        entity.RequiredLengthMm = dto.RequiredLengthMm;
        entity.StatusId = dto.StatusId;
        entity.CustomerSpecification = dto.CustomerSpecification;
        entity.QualityReleaseId = dto.QualityReleaseId;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.UomId = dto.UomId;
        entity.IsActive = dto.IsActive;
    }
}