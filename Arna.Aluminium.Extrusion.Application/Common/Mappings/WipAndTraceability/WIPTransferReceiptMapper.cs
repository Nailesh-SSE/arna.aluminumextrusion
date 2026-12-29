using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class WIPTransferReceiptMapper
{
    public static WIPTransferReceiptRecordDto ToDto(this Domain.Entities.Core.WIPTransferReceipt entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ReceiptNo = entity.ReceiptNo,
            WIPTransferId = entity.WIPTransferId,
            DestinationWIPBatchId = entity.DestinationWIPBatchId,
            ReceivedQuantity = entity.ReceivedQuantity,
            UomId = entity.UomId,
            ReceivedWeight = entity.ReceivedWeight,
            ReceivedByUserId = entity.ReceivedByUserId,
            ReceivedDateTime = entity.ReceivedDateTime,
            ReasonCodeId = entity.ReasonCodeId,
            RequestKey = entity.RequestKey,
            ReversalOfReceiptId = entity.ReversalOfReceiptId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.WIPTransferReceipt entity, WIPTransferReceiptRecordDto dto)
    {
        entity.ReceiptNo = dto.ReceiptNo;
        entity.WIPTransferId = dto.WIPTransferId;
        entity.DestinationWIPBatchId = dto.DestinationWIPBatchId;
        entity.ReceivedQuantity = dto.ReceivedQuantity;
        entity.UomId = dto.UomId;
        entity.ReceivedWeight = dto.ReceivedWeight;
        entity.ReceivedByUserId = dto.ReceivedByUserId;
        entity.ReceivedDateTime = dto.ReceivedDateTime;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.RequestKey = dto.RequestKey;
        entity.ReversalOfReceiptId = dto.ReversalOfReceiptId;
        entity.IsActive = dto.IsActive;
    }
}