using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class NonConformanceMapper
{
    public static NonConformanceRecordDto ToDto(this Domain.Entities.Core.NonConformance entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            NCRNo = entity.NCRNo,
            RawMaterialLotId = entity.RawMaterialLotId,
            ProductionBatchId = entity.ProductionBatchId,
            QualityCheckId = entity.QualityCheckId,
            ProcessId = entity.ProcessId,
            ReasonCodeId = entity.ReasonCodeId,
            Severity = entity.Severity,
            Disposition = entity.Disposition,
            StatusId = entity.StatusId,
            RaisedByUserId = entity.RaisedByUserId,
            WIPBatchId = entity.WIPBatchId,
            AffectedQuantity = entity.AffectedQuantity,
            UomId = entity.UomId,
            AffectedWeight = entity.AffectedWeight,
            ProductionRejectionId = entity.ProductionRejectionId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.NonConformance entity, NonConformanceRecordDto dto)
    {
        entity.NCRNo = dto.NCRNo;
        entity.RawMaterialLotId = dto.RawMaterialLotId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.QualityCheckId = dto.QualityCheckId;
        entity.ProcessId = dto.ProcessId;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.Severity = dto.Severity;
        entity.Disposition = dto.Disposition;
        entity.StatusId = dto.StatusId;
        entity.RaisedByUserId = dto.RaisedByUserId;
        entity.WIPBatchId = dto.WIPBatchId;
        entity.AffectedQuantity = dto.AffectedQuantity;
        entity.UomId = dto.UomId;
        entity.AffectedWeight = dto.AffectedWeight;
        entity.ProductionRejectionId = dto.ProductionRejectionId;
        entity.IsActive = dto.IsActive;
    }
}