using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.SurfaceTreatmentAndFinishing;

public static class SurfaceTreatmentOrderMapper
{
    public static SurfaceTreatmentOrderRecordDto ToDto(this Domain.Entities.Core.SurfaceTreatmentOrder entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            OrderNo = entity.OrderNo,
            SalesOrderId = entity.SalesOrderId,
            FinishMasterId = entity.FinishMasterId,
            TreatmentMasterId = entity.TreatmentMasterId,
            VendorSupplierId = entity.VendorSupplierId,
            StatusId = entity.StatusId,
            ProductionOperationId = entity.ProductionOperationId,
            RequiredDate = entity.RequiredDate,
            OperatorUserId = entity.OperatorUserId,
            IsOutsourced = entity.IsOutsourced,
            RequestKey = entity.RequestKey,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.SurfaceTreatmentOrder entity, SurfaceTreatmentOrderRecordDto dto)
    {
        entity.OrderNo = dto.OrderNo;
        entity.SalesOrderId = dto.SalesOrderId;
        entity.FinishMasterId = dto.FinishMasterId;
        entity.TreatmentMasterId = dto.TreatmentMasterId;
        entity.VendorSupplierId = dto.VendorSupplierId;
        entity.StatusId = dto.StatusId;
        entity.ProductionOperationId = dto.ProductionOperationId;
        entity.RequiredDate = dto.RequiredDate;
        entity.OperatorUserId = dto.OperatorUserId;
        entity.IsOutsourced = dto.IsOutsourced;
        entity.RequestKey = dto.RequestKey;
        entity.IsActive = dto.IsActive;
    }
}