using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class CastingBatchMapper
{
    public static CastingBatchRecordDto ToDto(this Domain.Entities.Core.CastingBatch entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BatchNo = entity.BatchNo,
            MachineId = entity.MachineId,
            AlloyId = entity.AlloyId,
            Diameter = entity.Diameter,
            Weight = entity.Weight,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            OperatorUserId = entity.OperatorUserId,
            StatusId = entity.StatusId,
            BilletCastMasterId = entity.BilletCastMasterId,
            NoOfBillets = entity.NoOfBillets,
            WarehouseLocationId = entity.WarehouseLocationId,
            OutputQuantity = entity.OutputQuantity,
            OutputUomId = entity.OutputUomId,
            LossWeight = entity.LossWeight,
            OutputLotId = entity.OutputLotId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.CastingBatch entity, CastingBatchRecordDto dto)
    {
        entity.BatchNo = dto.BatchNo;
        entity.MachineId = dto.MachineId;
        entity.AlloyId = dto.AlloyId;
        entity.Diameter = dto.Diameter;
        entity.Weight = dto.Weight;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.OperatorUserId = dto.OperatorUserId;
        entity.StatusId = dto.StatusId;
        entity.BilletCastMasterId = dto.BilletCastMasterId;
        entity.NoOfBillets = dto.NoOfBillets;
        entity.WarehouseLocationId = dto.WarehouseLocationId;
        entity.OutputQuantity = dto.OutputQuantity;
        entity.OutputUomId = dto.OutputUomId;
        entity.LossWeight = dto.LossWeight;
        entity.OutputLotId = dto.OutputLotId;
        entity.IsActive = dto.IsActive;
    }
}