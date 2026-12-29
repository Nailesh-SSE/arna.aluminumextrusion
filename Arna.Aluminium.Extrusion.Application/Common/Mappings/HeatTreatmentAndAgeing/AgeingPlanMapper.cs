using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.HeatTreatmentAndAgeing;

public static class AgeingPlanMapper
{
    public static AgeingPlanRecordDto ToDto(this Domain.Entities.Core.AgeingPlan entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            PlanNo = entity.PlanNo,
            ProfileId = entity.ProfileId,
            TemperId = entity.TemperId,
            MachineProcessMappingId = entity.MachineProcessMappingId,
            TargetTemperature = entity.TargetTemperature,
            SoakTimeMinutes = entity.SoakTimeMinutes,
            PlanDate = entity.PlanDate,
            StatusId = entity.StatusId,
            AgeingType = entity.AgeingType,
            RampRate = entity.RampRate,
            CoolingMethod = entity.CoolingMethod,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.AgeingPlan entity, AgeingPlanRecordDto dto)
    {
        entity.PlanNo = dto.PlanNo;
        entity.ProfileId = dto.ProfileId;
        entity.TemperId = dto.TemperId;
        entity.MachineProcessMappingId = dto.MachineProcessMappingId;
        entity.TargetTemperature = dto.TargetTemperature;
        entity.SoakTimeMinutes = dto.SoakTimeMinutes;
        entity.PlanDate = dto.PlanDate;
        entity.StatusId = dto.StatusId;
        entity.AgeingType = dto.AgeingType;
        entity.RampRate = dto.RampRate;
        entity.CoolingMethod = dto.CoolingMethod;
        entity.IsActive = dto.IsActive;
    }
}