using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class PlantViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch selection is required")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant Code is required")]
    [StringLength(30, ErrorMessage = "Plant Code cannot exceed 30 characters")]
    public string PlantCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant Name is required")]
    [StringLength(150, ErrorMessage = "Plant Name cannot exceed 150 characters")]
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant Address is required")]
    [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters")]
    public string? Address1 { get; set; }

    [Required(ErrorMessage = "State is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid State")]
    public int? StateId { get; set; }
    public string? StateName { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    public string? City { get; set; }

    [Required(ErrorMessage = "Pincode is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be a 6-digit number")]
    public string? Pincode { get; set; }
    public bool IsActive { get; set; } = true;
}
