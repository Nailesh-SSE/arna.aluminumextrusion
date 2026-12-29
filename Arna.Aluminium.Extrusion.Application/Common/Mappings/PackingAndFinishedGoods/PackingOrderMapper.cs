using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.PackingAndFinishedGoods;

public static class PackingOrderMapper
{
    public static PackingOrderRecordDto ToDto(this Domain.Entities.Core.PackingOrder entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            PackingOrderNo = entity.PackingOrderNo,
            SalesOrderId = entity.SalesOrderId,
            ProductionOrderId = entity.ProductionOrderId,
            StatusId = entity.StatusId,
            PlannedDate = entity.PlannedDate,
            RequestKey = entity.RequestKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.PackingOrder entity, PackingOrderRecordDto dto)
    {
        entity.PackingOrderNo = dto.PackingOrderNo;
        entity.SalesOrderId = dto.SalesOrderId;
        entity.ProductionOrderId = dto.ProductionOrderId;
        entity.StatusId = dto.StatusId;
        entity.PlannedDate = dto.PlannedDate;
        entity.RequestKey = dto.RequestKey;
        entity.IsActive = dto.IsActive;
    }
}