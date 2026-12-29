using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class ReworkResultMapper
{
    public static ReworkResultRecordDto ToDto(this Domain.Entities.Core.ReworkResult entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ReworkOrderId = entity.ReworkOrderId,
            CompletionDate = entity.CompletionDate,
            GoodQuantity = entity.GoodQuantity,
            RejectedQuantity = entity.RejectedQuantity,
            CompletedByUserId = entity.CompletedByUserId,
            GoodWeight = entity.GoodWeight,
            RejectedWeight = entity.RejectedWeight,
            OutputWIPBatchId = entity.OutputWIPBatchId,
            ProductionRejectionId = entity.ProductionRejectionId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.ReworkResult entity, ReworkResultRecordDto dto)
    {
        entity.ReworkOrderId = dto.ReworkOrderId;
        entity.CompletionDate = dto.CompletionDate;
        entity.GoodQuantity = dto.GoodQuantity;
        entity.RejectedQuantity = dto.RejectedQuantity;
        entity.CompletedByUserId = dto.CompletedByUserId;
        entity.GoodWeight = dto.GoodWeight;
        entity.RejectedWeight = dto.RejectedWeight;
        entity.OutputWIPBatchId = dto.OutputWIPBatchId;
        entity.ProductionRejectionId = dto.ProductionRejectionId;
        entity.IsActive = dto.IsActive;
    }
}