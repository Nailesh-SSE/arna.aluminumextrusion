using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.MeltingAndCasting;

public static class MeltingProcessLogMapper
{
    public static MeltingProcessLogRecordDto ToDto(this Domain.Entities.Core.MeltingProcessLog entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            MeltingBatchId = entity.MeltingBatchId,
            ProcessId = entity.ProcessId,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            UserId = entity.UserId,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.MeltingProcessLog entity, MeltingProcessLogRecordDto dto)
    {
        entity.MeltingBatchId = dto.MeltingBatchId;
        entity.ProcessId = dto.ProcessId;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.UserId = dto.UserId;
        entity.IsActive = dto.IsActive;
    }
}