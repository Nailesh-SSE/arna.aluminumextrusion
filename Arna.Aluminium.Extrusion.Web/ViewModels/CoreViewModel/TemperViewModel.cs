using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class TemperViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Temper Code is required")]
    [StringLength(30, ErrorMessage = "Temper Code cannot exceed 30 characters")]
    public string TemperCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Temper Name is required")]
    [StringLength(100, ErrorMessage = "Temper Name cannot exceed 100 characters")]
    public string TemperName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Temper Type cannot exceed 50 characters")]
    public string? TemperType { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
