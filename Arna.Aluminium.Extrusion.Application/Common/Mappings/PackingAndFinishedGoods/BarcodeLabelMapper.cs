using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class BarcodeLabelMapper
{
    public static BarcodeLabelRecordDto ToDto(this Domain.Entities.Core.BarcodeLabel entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BarcodeType = entity.BarcodeType,
            BarcodeValue = entity.BarcodeValue,
            EntityType = entity.EntityType,
            EntityId = entity.EntityId,
            LabelType = entity.LabelType,
            PrintedOn = entity.PrintedOn,
            PrintStatus = entity.PrintStatus,
            IsPrimary = entity.IsPrimary,
            EntityReferenceNo = entity.EntityReferenceNo,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.BarcodeLabel entity, BarcodeLabelRecordDto dto)
    {
        entity.BarcodeType = dto.BarcodeType;
        entity.BarcodeValue = dto.BarcodeValue;
        entity.EntityType = dto.EntityType;
        entity.EntityId = dto.EntityId;
        entity.LabelType = dto.LabelType;
        entity.PrintedOn = dto.PrintedOn;
        entity.PrintStatus = dto.PrintStatus;
        entity.IsPrimary = dto.IsPrimary;
        entity.EntityReferenceNo = dto.EntityReferenceNo;
        entity.IsActive = dto.IsActive;
    }
}