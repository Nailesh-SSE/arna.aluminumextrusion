using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.SurfaceTreatmentAndFinishing;

public static class SurfaceVendorMovementMapper
{
    public static SurfaceVendorMovementRecordDto ToDto(this Domain.Entities.Core.SurfaceVendorMovement entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            SurfaceTreatmentItemId = entity.SurfaceTreatmentItemId,
            MovementType = entity.MovementType,
            DispatchId = entity.DispatchId,
            DocumentNo = entity.DocumentNo,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            MovementDateTime = entity.MovementDateTime,
            PerformedByUserId = entity.PerformedByUserId,
            RequestKey = entity.RequestKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.SurfaceVendorMovement entity, SurfaceVendorMovementRecordDto dto)
    {
        entity.SurfaceTreatmentItemId = dto.SurfaceTreatmentItemId;
        entity.MovementType = dto.MovementType;
        entity.DispatchId = dto.DispatchId;
        entity.DocumentNo = dto.DocumentNo;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.MovementDateTime = dto.MovementDateTime;
        entity.PerformedByUserId = dto.PerformedByUserId;
        entity.RequestKey = dto.RequestKey;
        entity.IsActive = dto.IsActive;
    }
}