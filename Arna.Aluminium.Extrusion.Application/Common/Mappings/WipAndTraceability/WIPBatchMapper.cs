using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class WIPBatchMapper
{
    public static WIPBatchRecordDto ToDto(this Domain.Entities.Core.WIPBatch entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ProductionBatchId = entity.ProductionBatchId,
            ProcessId = entity.ProcessId,
            WarehouseLocationId = entity.WarehouseLocationId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            BarcodeId = entity.BarcodeId,
            StatusId = entity.StatusId,
            WIPBatchNo = entity.WIPBatchNo,
            ProductionOutputId = entity.ProductionOutputId,
            ProductionOperationId = entity.ProductionOperationId,
            ReceivedDateTime = entity.ReceivedDateTime,
            ClosedDateTime = entity.ClosedDateTime,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.WIPBatch entity, WIPBatchRecordDto dto)
    {
        entity.ProductionBatchId = dto.ProductionBatchId;
        entity.ProcessId = dto.ProcessId;
        entity.WarehouseLocationId = dto.WarehouseLocationId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.BarcodeId = dto.BarcodeId;
        entity.StatusId = dto.StatusId;
        entity.WIPBatchNo = dto.WIPBatchNo;
        entity.ProductionOutputId = dto.ProductionOutputId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.ReceivedDateTime = dto.ReceivedDateTime;
        entity.ClosedDateTime = dto.ClosedDateTime;
        entity.IsActive = dto.IsActive;
    }
}