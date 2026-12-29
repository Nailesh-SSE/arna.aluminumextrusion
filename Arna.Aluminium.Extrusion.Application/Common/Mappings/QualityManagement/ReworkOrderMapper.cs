using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class ReworkOrderMapper
{
    public static ReworkOrderRecordDto ToDto(this Domain.Entities.Core.ReworkOrder entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ReworkNo = entity.ReworkNo,
            NonConformanceId = entity.NonConformanceId,
            ProductionBatchId = entity.ProductionBatchId,
            ReworkProcessId = entity.ReworkProcessId,
            PlannedQuantity = entity.PlannedQuantity,
            PlannedByUserId = entity.PlannedByUserId,
            StatusId = entity.StatusId,
            SourceWIPBatchId = entity.SourceWIPBatchId,
            UomId = entity.UomId,
            PlannedWeight = entity.PlannedWeight,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.ReworkOrder entity, ReworkOrderRecordDto dto)
    {
        entity.ReworkNo = dto.ReworkNo;
        entity.NonConformanceId = dto.NonConformanceId;
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.ReworkProcessId = dto.ReworkProcessId;
        entity.PlannedQuantity = dto.PlannedQuantity;
        entity.PlannedByUserId = dto.PlannedByUserId;
        entity.StatusId = dto.StatusId;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.UomId = dto.UomId;
        entity.PlannedWeight = dto.PlannedWeight;
        entity.IsActive = dto.IsActive;
    }
}