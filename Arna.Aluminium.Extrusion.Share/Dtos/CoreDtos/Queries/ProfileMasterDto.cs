using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProfileToleranceDto
{
    public int Id { get; set; }
    public int ProfileDimensionId { get; set; }
    public decimal? LowerTolerance { get; set; }
    public decimal? UpperTolerance { get; set; }
    public string? ToleranceStandard { get; set; }
    public bool IsActive { get; set; }
}

public class ProfileDimensionDto
{
    public int Id { get; set; }
    public int ProfileId { get; set; }
    public string DimensionCode { get; set; } = string.Empty;
    public string DimensionName { get; set; } = string.Empty;
    public decimal NominalValue { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public int InspectionOrder { get; set; }
    public bool IsCritical { get; set; }
    public bool IsActive { get; set; }
    public ProfileToleranceDto? Tolerance { get; set; }
}

public class ProfilePlantMappingDto
{
    public int Id { get; set; }
    public int ProfileId { get; set; }
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public int? DefaultProcessRouteId { get; set; }
    public string? DefaultRouteName { get; set; }
    public bool IsActive { get; set; }
}

public class ProfileMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string? DrawingNumber { get; set; }
    public string? DrawingImage { get; set; }
    public int AlloyId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public string AlloyName { get; set; } = string.Empty;
    public int? TemperId { get; set; }
    public string? TemperCode { get; set; }
    public string? TemperName { get; set; }
    public decimal? NominalWeightPerMeterKg { get; set; }
    public decimal? StandardLengthMm { get; set; }
    public bool IsCustomProfile { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<ProfileDimensionDto> Dimensions { get; set; } = new();
    public List<ProfilePlantMappingDto> PlantMappings { get; set; } = new();
}
