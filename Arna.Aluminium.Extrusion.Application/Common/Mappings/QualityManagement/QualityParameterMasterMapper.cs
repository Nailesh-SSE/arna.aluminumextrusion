using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Application.Common.Mappings.QualityManagement;

public static class QualityParameterMasterMapper
{
    public static QualityParameterMasterRecordDto ToDto(this Domain.Entities.Core.QualityParameterMaster entity) => new()
    {
        Id = entity.Id,
        CompanyId = entity.CompanyId,
        BranchId = entity.BranchId,
        PlantId = entity.PlantId,
            ParameterCode = entity.ParameterCode,
            ParameterName = entity.ParameterName,
            ParameterType = entity.ParameterType,
            DefaultUomId = entity.DefaultUomId,
            Description = entity.Description,
        IsActive = entity.IsActive
    };

    public static void ApplyFrom(this Domain.Entities.Core.QualityParameterMaster entity, QualityParameterMasterRecordDto dto)
    {
        entity.ParameterCode = dto.ParameterCode;
        entity.ParameterName = dto.ParameterName;
        entity.ParameterType = dto.ParameterType;
        entity.DefaultUomId = dto.DefaultUomId;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
    }
}