using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.HeatTreatmentAndAgeing;

public static class AgeingBatchMapper
{
    public static AgeingBatchRecordDto ToDto(this Domain.Entities.Core.AgeingBatch entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            Code = entity.Code,
            FurnaceId = entity.FurnaceId,
            ChargeDate = entity.ChargeDate,
            ChargeShiftId = entity.ChargeShiftId,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            StatusId = entity.StatusId,
            AgeingPlanId = entity.AgeingPlanId,
            TargetTemperature = entity.TargetTemperature,
            TargetSoakTimeMinutes = entity.TargetSoakTimeMinutes,
            ActualPeakTemperature = entity.ActualPeakTemperature,
            ActualSoakTimeMinutes = entity.ActualSoakTimeMinutes,
            OperatorUserId = entity.OperatorUserId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.AgeingBatch entity, AgeingBatchRecordDto dto)
    {
        entity.Code = dto.Code;
        entity.FurnaceId = dto.FurnaceId;
        entity.ChargeDate = dto.ChargeDate;
        entity.ChargeShiftId = dto.ChargeShiftId;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.StatusId = dto.StatusId;
        entity.AgeingPlanId = dto.AgeingPlanId;
        entity.TargetTemperature = dto.TargetTemperature;
        entity.TargetSoakTimeMinutes = dto.TargetSoakTimeMinutes;
        entity.ActualPeakTemperature = dto.ActualPeakTemperature;
        entity.ActualSoakTimeMinutes = dto.ActualSoakTimeMinutes;
        entity.OperatorUserId = dto.OperatorUserId;
        entity.IsActive = dto.IsActive;
    }
}