using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;

public static class BatchGenealogyMapper
{
    public static BatchGenealogyRecordDto ToDto(this Domain.Entities.Core.BatchGenealogy entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ParentBatchId = entity.ParentBatchId,
            ChildBatchId = entity.ChildBatchId,
            GenealogyType = entity.GenealogyType,
            ProductionOperationId = entity.ProductionOperationId,
            Quantity = entity.Quantity,
            UomId = entity.UomId,
            Weight = entity.Weight,
            TransactionDateTime = entity.TransactionDateTime,
            PerformedByUserId = entity.PerformedByUserId,
            EventKey = entity.EventKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.BatchGenealogy entity, BatchGenealogyRecordDto dto)
    {
        entity.ParentBatchId = dto.ParentBatchId;
        entity.ChildBatchId = dto.ChildBatchId;
        entity.GenealogyType = dto.GenealogyType;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.Quantity = dto.Quantity;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight;
        entity.TransactionDateTime = dto.TransactionDateTime;
        entity.PerformedByUserId = dto.PerformedByUserId;
        entity.EventKey = dto.EventKey;
        entity.IsActive = dto.IsActive;
    }
}