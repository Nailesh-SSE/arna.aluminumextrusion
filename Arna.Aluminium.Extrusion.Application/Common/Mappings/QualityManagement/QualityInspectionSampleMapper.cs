using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityInspectionSampleMapper
{
    public static QualityInspectionSampleRecordDto ToDto(this Domain.Entities.Core.QualityInspectionSample entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            QualityCheckId = entity.QualityCheckId,
            SampleNo = entity.SampleNo,
            SampleIdentifier = entity.SampleIdentifier,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityInspectionSample entity, QualityInspectionSampleRecordDto dto)
    {
        entity.QualityCheckId = dto.QualityCheckId;
        entity.SampleNo = dto.SampleNo;
        entity.SampleIdentifier = dto.SampleIdentifier;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.IsActive = dto.IsActive;
    }
}