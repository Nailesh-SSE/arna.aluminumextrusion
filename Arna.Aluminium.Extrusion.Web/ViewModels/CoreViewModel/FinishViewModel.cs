using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class FinishViewModel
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

    [Required(ErrorMessage = "Finish Code is required")]
    [StringLength(30, ErrorMessage = "Finish Code cannot exceed 30 characters")]
    public string FinishCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Finish Name is required")]
    [StringLength(100, ErrorMessage = "Finish Name cannot exceed 100 characters")]
    public string FinishName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Finish Category is required")]
    [StringLength(50, ErrorMessage = "Finish Category cannot exceed 50 characters")]
    public string FinishCategory { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public List<FinishTreatmentMappingViewModel> Steps { get; set; } = new();
}

public class FinishTreatmentMappingViewModel
{
    public int Id { get; set; }
    public int FinishMasterId { get; set; }

    [Required(ErrorMessage = "Sequence number is required")]
    [Range(1, 999, ErrorMessage = "Sequence number must be at least 1")]
    public int SequenceNo { get; set; }

    [Required(ErrorMessage = "Treatment is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid treatment")]
    public int TreatmentMasterId { get; set; }
    public string TreatmentCode { get; set; } = string.Empty;
    public string TreatmentName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Step description cannot exceed 500 characters")]
    public string? StepDescription { get; set; }

    public bool IsActive { get; set; } = true;
}
