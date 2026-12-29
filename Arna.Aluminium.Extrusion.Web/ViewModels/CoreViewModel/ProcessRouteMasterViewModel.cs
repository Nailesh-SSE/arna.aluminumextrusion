using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ProcessRouteMasterViewModel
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

    [Required(ErrorMessage = "Route Code is required")]
    [StringLength(50, ErrorMessage = "Route Code cannot exceed 50 characters")]
    public string RouteCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Route Name is required")]
    [StringLength(150, ErrorMessage = "Route Name cannot exceed 150 characters")]
    public string RouteName { get; set; } = string.Empty;

    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }

    [Required(ErrorMessage = "Version number is required")]
    [Range(1, 999, ErrorMessage = "Version number must be at least 1")]
    public int VersionNo { get; set; } = 1;

    [Required(ErrorMessage = "Effective From date is required")]
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;

    public DateTime? EffectiveTo { get; set; }

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public int StepCount { get; set; }
    public List<ProcessRouteStepViewModel> Steps { get; set; } = new();
}
