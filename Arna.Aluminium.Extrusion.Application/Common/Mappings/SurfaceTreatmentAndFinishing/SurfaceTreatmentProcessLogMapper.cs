using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.SurfaceTreatmentAndFinishing;

public static class SurfaceTreatmentProcessLogMapper
{
    public static SurfaceTreatmentProcessLogRecordDto ToDto(this Domain.Entities.Core.SurfaceTreatmentProcessLog entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            SurfaceTreatmentOrderId = entity.SurfaceTreatmentOrderId,
            MachineId = entity.MachineId,
            SequenceNo = entity.SequenceNo,
            TreatmentMasterId = entity.TreatmentMasterId,
            OperatorUserId = entity.OperatorUserId,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            InputQuantity = entity.InputQuantity,
            OutputQuantity = entity.OutputQuantity,
            InputWeight = entity.InputWeight,
            OutputWeight = entity.OutputWeight,
            ParameterData = entity.ParameterData,
            StatusId = entity.StatusId,
            SurfaceTreatmentItemId = entity.SurfaceTreatmentItemId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.SurfaceTreatmentProcessLog entity, SurfaceTreatmentProcessLogRecordDto dto)
    {
        entity.SurfaceTreatmentOrderId = dto.SurfaceTreatmentOrderId;
        entity.MachineId = dto.MachineId;
        entity.SequenceNo = dto.SequenceNo;
        entity.TreatmentMasterId = dto.TreatmentMasterId;
        entity.OperatorUserId = dto.OperatorUserId;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.InputQuantity = dto.InputQuantity;
        entity.OutputQuantity = dto.OutputQuantity;
        entity.InputWeight = dto.InputWeight;
        entity.OutputWeight = dto.OutputWeight;
        entity.ParameterData = dto.ParameterData;
        entity.StatusId = dto.StatusId;
        entity.SurfaceTreatmentItemId = dto.SurfaceTreatmentItemId;
        entity.IsActive = dto.IsActive;
    }
}