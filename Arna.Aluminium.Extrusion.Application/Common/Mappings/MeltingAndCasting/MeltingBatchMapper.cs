using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class MeltingBatchMapper
{
    public static MeltingBatchRecordDto ToDto(this Domain.Entities.Core.MeltingBatch entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            MachineId = entity.MachineId,
            Code = entity.Code,
            HeatNo = entity.HeatNo,
            TargetAlloyId = entity.TargetAlloyId,
            ActualAlloyId = entity.ActualAlloyId,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            OperatorUserId = entity.OperatorUserId,
            SupervisorUserId = entity.SupervisorUserId,
            TotalInputWeight = entity.TotalInputWeight,
            TotalOutputWeight = entity.TotalOutputWeight,
            RejectedWeight = entity.RejectedWeight,
            StatusId = entity.StatusId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.MeltingBatch entity, MeltingBatchRecordDto dto)
    {
        entity.MachineId = dto.MachineId;
        entity.Code = dto.Code;
        entity.HeatNo = dto.HeatNo;
        entity.TargetAlloyId = dto.TargetAlloyId;
        entity.ActualAlloyId = dto.ActualAlloyId;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.OperatorUserId = dto.OperatorUserId;
        entity.SupervisorUserId = dto.SupervisorUserId;
        entity.TotalInputWeight = dto.TotalInputWeight;
        entity.TotalOutputWeight = dto.TotalOutputWeight;
        entity.RejectedWeight = dto.RejectedWeight;
        entity.StatusId = dto.StatusId;
        entity.IsActive = dto.IsActive;
    }
}