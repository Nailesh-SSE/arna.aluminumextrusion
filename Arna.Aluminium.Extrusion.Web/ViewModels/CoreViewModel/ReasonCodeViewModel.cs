using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ReasonCodeViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    public int? PlantId { get; set; }
    public string? PlantName { get; set; }

    [Required(ErrorMessage = "Reason Type is required")]
    [StringLength(50, ErrorMessage = "Reason Type cannot exceed 50 characters")]
    public string ReasonType { get; set; } = "REJECTION";

    [Required(ErrorMessage = "Reason Code is required")]
    [StringLength(30, ErrorMessage = "Reason Code cannot exceed 30 characters")]
    public string ReasonCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reason Name is required")]
    [StringLength(100, ErrorMessage = "Reason Name cannot exceed 100 characters")]
    public string ReasonName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
