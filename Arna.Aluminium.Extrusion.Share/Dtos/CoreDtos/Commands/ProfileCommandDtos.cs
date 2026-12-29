using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateProfileToleranceDto
{
    public decimal? LowerTolerance { get; set; }
    public decimal? UpperTolerance { get; set; }

    [StringLength(50, ErrorMessage = "Tolerance standard cannot exceed 50 characters.")]
    public string? ToleranceStandard { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateProfileToleranceDto
{
    [Required(ErrorMessage = "Tolerance identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid tolerance identifier.")]
    public int Id { get; set; }

    public int ProfileDimensionId { get; set; }
    public decimal? LowerTolerance { get; set; }
    public decimal? UpperTolerance { get; set; }

    [StringLength(50, ErrorMessage = "Tolerance standard cannot exceed 50 characters.")]
    public string? ToleranceStandard { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CreateProfileDimensionDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Dimension code is required.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Dimension code must be between 1 and 50 characters.")]
    public string DimensionCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dimension name is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Dimension name must be between 1 and 100 characters.")]
    public string DimensionName { get; set; } = string.Empty;

    [Range(0.01, 10000.0, ErrorMessage = "Nominal dimension value must be greater than zero.")]
    public decimal NominalValue { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    public int InspectionOrder { get; set; } = 1;
    public bool IsCritical { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public CreateProfileToleranceDto? Tolerance { get; set; }
}

public class UpdateProfileDimensionDto
{
    [Required(ErrorMessage = "Dimension identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid dimension identifier.")]
    public int Id { get; set; }

    public int ProfileId { get; set; }

    [Required(ErrorMessage = "Dimension code is required.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Dimension code must be between 1 and 50 characters.")]
    public string DimensionCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dimension name is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Dimension name must be between 1 and 100 characters.")]
    public string DimensionName { get; set; } = string.Empty;

    [Range(0.01, 10000.0, ErrorMessage = "Nominal dimension value must be greater than zero.")]
    public decimal NominalValue { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    public int InspectionOrder { get; set; } = 1;
    public bool IsCritical { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
    public UpdateProfileToleranceDto? Tolerance { get; set; }
}

public class CreateProfilePlantMappingDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    public int? DefaultProcessRouteId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateProfilePlantMappingDto
{
    [Required(ErrorMessage = "Plant mapping identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid plant mapping identifier.")]
    public int Id { get; set; }

    public int ProfileId { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    public int? DefaultProcessRouteId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CreateProfileMasterDto
{
    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Item is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item.")]
    public int ItemId { get; set; }

    [Required(ErrorMessage = "Profile code is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Profile code must be between 2 and 50 characters.")]
    public string ProfileCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Profile name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Profile name must be between 2 and 100 characters.")]
    public string ProfileName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Drawing number cannot exceed 50 characters.")]
    public string? DrawingNumber { get; set; }

    public string? DrawingImage { get; set; }

    [Required(ErrorMessage = "Alloy is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an alloy.")]
    public int AlloyId { get; set; }

    public int? TemperId { get; set; }

    [Range(0.010, 100.000, ErrorMessage = "Nominal weight per meter must be between 0.010 kg/m and 100.000 kg/m.")]
    public decimal? NominalWeightPerMeterKg { get; set; }

    [Range(500.0, 15000.0, ErrorMessage = "Standard extrusion length must be between 500 mm and 15,000 mm.")]
    public decimal? StandardLengthMm { get; set; }

    public bool IsCustomProfile { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }

    public List<CreateProfileDimensionDto> Dimensions { get; set; } = new();
    public List<CreateProfilePlantMappingDto> PlantMappings { get; set; } = new();
}

public class UpdateProfileMasterDto
{
    [Required(ErrorMessage = "Profile identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid profile identifier.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Item is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item.")]
    public int ItemId { get; set; }

    [Required(ErrorMessage = "Profile code is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Profile code must be between 2 and 50 characters.")]
    public string ProfileCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Profile name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Profile name must be between 2 and 100 characters.")]
    public string ProfileName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Drawing number cannot exceed 50 characters.")]
    public string? DrawingNumber { get; set; }

    public string? DrawingImage { get; set; }

    [Required(ErrorMessage = "Alloy is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an alloy.")]
    public int AlloyId { get; set; }

    public int? TemperId { get; set; }

    [Range(0.010, 100.000, ErrorMessage = "Nominal weight per meter must be between 0.010 kg/m and 100.000 kg/m.")]
    public decimal? NominalWeightPerMeterKg { get; set; }

    [Range(500.0, 15000.0, ErrorMessage = "Standard extrusion length must be between 500 mm and 15,000 mm.")]
    public decimal? StandardLengthMm { get; set; }

    public bool IsCustomProfile { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }

    public List<UpdateProfileDimensionDto> Dimensions { get; set; } = new();
    public List<UpdateProfilePlantMappingDto> PlantMappings { get; set; } = new();
}
