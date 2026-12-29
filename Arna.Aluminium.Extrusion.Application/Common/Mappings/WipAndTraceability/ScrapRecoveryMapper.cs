using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class ScrapRecoveryMapper
{
    public static ScrapRecoveryRecordDto ToDto(this Domain.Entities.Core.ScrapRecovery entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ProductionRejectionId = entity.ProductionRejectionId,
            DestinationItemId = entity.DestinationItemId,
            RecoveryNo = entity.RecoveryNo,
            WIPBatchId = entity.WIPBatchId,
            RecoveryQuantity = entity.RecoveryQuantity,
            UomId = entity.UomId,
            RecoveryWeight = entity.RecoveryWeight,
            WarehouseLocationId = entity.WarehouseLocationId,
            RecoveryDateTime = entity.RecoveryDateTime,
            RecoveredByUserId = entity.RecoveredByUserId,
            StatusId = entity.StatusId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.ScrapRecovery entity, ScrapRecoveryRecordDto dto)
    {
        entity.ProductionRejectionId = dto.ProductionRejectionId;
        entity.DestinationItemId = dto.DestinationItemId;
        entity.RecoveryNo = dto.RecoveryNo;
        entity.WIPBatchId = dto.WIPBatchId;
        entity.RecoveryQuantity = dto.RecoveryQuantity;
        entity.UomId = dto.UomId;
        entity.RecoveryWeight = dto.RecoveryWeight;
        entity.WarehouseLocationId = dto.WarehouseLocationId;
        entity.RecoveryDateTime = dto.RecoveryDateTime;
        entity.RecoveredByUserId = dto.RecoveredByUserId;
        entity.StatusId = dto.StatusId;
        entity.IsActive = dto.IsActive;
    }
}