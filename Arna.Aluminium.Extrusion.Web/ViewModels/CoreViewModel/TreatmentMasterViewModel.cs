using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class TreatmentMasterViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treatment Code is required")]
    [StringLength(30, ErrorMessage = "Treatment Code cannot exceed 30 characters")]
    public string TreatmentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treatment Name is required")]
    [StringLength(100, ErrorMessage = "Treatment Name cannot exceed 100 characters")]
    public string TreatmentName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
