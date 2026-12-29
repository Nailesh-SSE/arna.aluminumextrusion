using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class DieMasterViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Die Code is required")]
    [StringLength(50, ErrorMessage = "Die Code cannot exceed 50 characters")]
    public string DieCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Die Name is required")]
    [StringLength(150, ErrorMessage = "Die Name cannot exceed 150 characters")]
    public string DieName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Profile is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid profile")]
    public int ProfileId { get; set; }
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Die Type cannot exceed 50 characters")]
    public string? DieType { get; set; }

    [Required(ErrorMessage = "Cavity Count is required")]
    [Range(1, 100, ErrorMessage = "Cavity Count must be between 1 and 100")]
    public int CavityCount { get; set; } = 1;

    public bool IsCustomDie { get; set; } = false;

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid status")]
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;

    public int? LocationId { get; set; }
    public string? LocationName { get; set; }

    [StringLength(2000, ErrorMessage = "Breakdown Reason cannot exceed 2000 characters")]
    public string? BreakdownReason { get; set; }

    public int? BOMId { get; set; }
    public string? BOMCode { get; set; }
    public string? BOMStatusName { get; set; }

    public bool IsActive { get; set; } = true;
}
