using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class HomogenizationBatchMapper
{
    public static HomogenizationBatchRecordDto ToDto(this Domain.Entities.Core.HomogenizationBatch entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            BatchNo = entity.BatchNo,
            FurnaceMachineProcessId = entity.FurnaceMachineProcessId,
            TargetTemperature = entity.TargetTemperature,
            TargetSoakTimeMinutes = entity.TargetSoakTimeMinutes,
            ActualPeakTemperature = entity.ActualPeakTemperature,
            ActualSoakTimeMinutes = entity.ActualSoakTimeMinutes,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            OperatorUserId = entity.OperatorUserId,
            StatusId = entity.StatusId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.HomogenizationBatch entity, HomogenizationBatchRecordDto dto)
    {
        entity.BatchNo = dto.BatchNo;
        entity.FurnaceMachineProcessId = dto.FurnaceMachineProcessId;
        entity.TargetTemperature = dto.TargetTemperature;
        entity.TargetSoakTimeMinutes = dto.TargetSoakTimeMinutes;
        entity.ActualPeakTemperature = dto.ActualPeakTemperature;
        entity.ActualSoakTimeMinutes = dto.ActualSoakTimeMinutes;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.OperatorUserId = dto.OperatorUserId;
        entity.StatusId = dto.StatusId;
        entity.IsActive = dto.IsActive;
    }
}