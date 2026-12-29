using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ProcessMasterViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Process Code is required")]
    [StringLength(30, ErrorMessage = "Process Code cannot exceed 30 characters")]
    public string ProcessCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Process Name is required")]
    [StringLength(100, ErrorMessage = "Process Name cannot exceed 100 characters")]
    public string ProcessName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Process Category is required")]
    [StringLength(50, ErrorMessage = "Process Category cannot exceed 50 characters")]
    public string ProcessCategory { get; set; } = "EXTRUSION";

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsQualityRelevant { get; set; } = false;
    public bool IsWipStage { get; set; } = true;

    public bool IsActive { get; set; } = true;
}
