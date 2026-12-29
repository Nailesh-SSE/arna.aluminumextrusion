using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class AlloyViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alloy Code is required")]
    [StringLength(30, ErrorMessage = "Alloy Code cannot exceed 30 characters")]
    public string AlloyCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alloy Name is required")]
    [StringLength(100, ErrorMessage = "Alloy Name cannot exceed 100 characters")]
    public string AlloyName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Standard Name cannot exceed 100 characters")]
    public string? StandardName { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
