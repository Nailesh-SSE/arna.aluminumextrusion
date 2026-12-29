using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class WIPTransactionMapper
{
    public static WIPTransactionRecordDto ToDto(this Domain.Entities.Core.WIPTransaction entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            WIPBatchId = entity.WIPBatchId,
            TransactionType = entity.TransactionType,
            FromProcessId = entity.FromProcessId,
            ToProcessId = entity.ToProcessId,
            FromLocationId = entity.FromLocationId,
            ToLocationId = entity.ToLocationId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            TransactionDate = entity.TransactionDate,
            PerformedByUserId = entity.PerformedByUserId,
            ReasonCodeId = entity.ReasonCodeId,
            ReferenceNo = entity.ReferenceNo,
            TransactionNo = entity.TransactionNo,
            RelatedWIPBatchId = entity.RelatedWIPBatchId,
            Direction = entity.Direction,
            EventKey = entity.EventKey,
            LegNo = entity.LegNo,
            ProductionOperationId = entity.ProductionOperationId,
            ProductionOutputId = entity.ProductionOutputId,
            ProductionRejectionId = entity.ProductionRejectionId,
            WIPTransferId = entity.WIPTransferId,
            WIPTransferReceiptId = entity.WIPTransferReceiptId,
            ReversalOfTransactionId = entity.ReversalOfTransactionId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.WIPTransaction entity, WIPTransactionRecordDto dto)
    {
        entity.WIPBatchId = dto.WIPBatchId;
        entity.TransactionType = dto.TransactionType;
        entity.FromProcessId = dto.FromProcessId;
        entity.ToProcessId = dto.ToProcessId;
        entity.FromLocationId = dto.FromLocationId;
        entity.ToLocationId = dto.ToLocationId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.TransactionDate = dto.TransactionDate;
        entity.PerformedByUserId = dto.PerformedByUserId;
        entity.ReasonCodeId = dto.ReasonCodeId;
        entity.ReferenceNo = dto.ReferenceNo;
        entity.TransactionNo = dto.TransactionNo;
        entity.RelatedWIPBatchId = dto.RelatedWIPBatchId;
        entity.Direction = dto.Direction;
        entity.EventKey = dto.EventKey;
        entity.LegNo = dto.LegNo;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.ProductionOutputId = dto.ProductionOutputId;
        entity.ProductionRejectionId = dto.ProductionRejectionId;
        entity.WIPTransferId = dto.WIPTransferId;
        entity.WIPTransferReceiptId = dto.WIPTransferReceiptId;
        entity.ReversalOfTransactionId = dto.ReversalOfTransactionId;
        entity.IsActive = dto.IsActive;
    }
}