using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class WIPTransferMapper
{
    public static WIPTransferRecordDto ToDto(this Domain.Entities.Core.WIPTransfer entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            TransferNo = entity.TransferNo,
            SourceWIPBatchId = entity.SourceWIPBatchId,
            FromProductionOperationId = entity.FromProductionOperationId,
            ToProductionOperationId = entity.ToProductionOperationId,
            FromLocationId = entity.FromLocationId,
            ToLocationId = entity.ToLocationId,
            TransferQuantity = entity.TransferQuantity,
            UomId = entity.UomId,
            TransferWeight = entity.TransferWeight,
            TransferDateTime = entity.TransferDateTime,
            TransferredByUserId = entity.TransferredByUserId,
            StatusId = entity.StatusId,
            ReasonCodeId = entity.ReasonCodeId,
            RequestKey = entity.RequestKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.WIPTransfer entity, WIPTransferRecordDto dto)
    {
        entity.TransferNo = dto.TransferNo;
        entity.SourceWIPBatchId = dto.SourceWIPBatchId;
        entity.FromProductionOperationId = dto.FromProductionOperationId;
        entity.ToProductionOperationId = dto.ToProductionOperationId;
        entity.FromLocationId = dto.FromLocationId;
        entity.ToLocationId = dto.ToLocationId;
        entity.TransferQuantity = dto.TransferQuantity;
        entity.UomId = dto.UomId;
        entity.TransferWeight = dto.TransferWeight;
        entity.TransferDateTime = dto.TransferDateTime;
        entity.TransferredByUserId = dto.TransferredByUserId;
        entity.StatusId = dto.StatusId;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.RequestKey = dto.RequestKey;
        entity.IsActive = dto.IsActive;
    }
}