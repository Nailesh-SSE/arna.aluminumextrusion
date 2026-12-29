using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ProfileViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid inventory item")]
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Profile Code is required")]
    [StringLength(50, ErrorMessage = "Profile Code cannot exceed 50 characters")]
    public string ProfileCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Profile Name is required")]
    [StringLength(150, ErrorMessage = "Profile Name cannot exceed 150 characters")]
    public string ProfileName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Drawing Number cannot exceed 100 characters")]
    public string? DrawingNumber { get; set; }

    public string? DrawingImage { get; set; }

    [Required(ErrorMessage = "Alloy is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid alloy")]
    public int AlloyId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public string AlloyName { get; set; } = string.Empty;

    public int? TemperId { get; set; }
    public string? TemperCode { get; set; }
    public string? TemperName { get; set; }

    [Range(0, 999999.999999, ErrorMessage = "Nominal weight must be non-negative")]
    public decimal? NominalWeightPerMeterKg { get; set; }

    [Range(0.001, 999999.999, ErrorMessage = "Standard length must be greater than 0")]
    public decimal? StandardLengthMm { get; set; }

    public bool IsCustomProfile { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public List<ProfileDimensionViewModel> Dimensions { get; set; } = new();

    public List<ProfilePlantMappingViewModel> PlantMappings { get; set; } = new();
}

public class ProfileDimensionViewModel
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required(ErrorMessage = "Dimension Code is required")]
    [StringLength(30, ErrorMessage = "Dimension Code cannot exceed 30 characters")]
    public string DimensionCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dimension Name is required")]
    [StringLength(100, ErrorMessage = "Dimension Name cannot exceed 100 characters")]
    public string DimensionName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nominal Value is required")]
    [Range(0.000001, 999999.999999, ErrorMessage = "Nominal Value must be greater than 0")]
    public decimal NominalValue { get; set; }

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string UomName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inspection Order is required")]
    [Range(1, 9999, ErrorMessage = "Inspection Order must be at least 1")]
    public int InspectionOrder { get; set; } = 1;

    public bool IsCritical { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public ProfileToleranceViewModel? Tolerance { get; set; }
}

public class ProfileToleranceViewModel
{
    public int Id { get; set; }
    public int ProfileDimensionId { get; set; }

    [Range(-999999.999999, 0, ErrorMessage = "Lower Tolerance must be less than or equal to 0")]
    public decimal? LowerTolerance { get; set; }

    [Range(0, 999999.999999, ErrorMessage = "Upper Tolerance must be greater than or equal to 0")]
    public decimal? UpperTolerance { get; set; }

    [StringLength(100, ErrorMessage = "Tolerance Standard cannot exceed 100 characters")]
    public string? ToleranceStandard { get; set; }

    public bool IsActive { get; set; } = true;
}

public class ProfilePlantMappingViewModel
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    public int? DefaultProcessRouteId { get; set; }
    public string? DefaultProcessRouteName { get; set; }

    public bool IsActive { get; set; } = true;
}
