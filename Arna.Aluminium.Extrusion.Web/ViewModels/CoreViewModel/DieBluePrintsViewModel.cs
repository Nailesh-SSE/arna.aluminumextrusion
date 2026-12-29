using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class DieBluePrintsViewModel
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

    [Required(ErrorMessage = "Development Number is required")]
    [StringLength(50, ErrorMessage = "Development Number cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\-_/]+$", ErrorMessage = "Development Number contains invalid characters")]
    public string DevelopmentNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Technical Review reference is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Technical Feasibility Review")]
    public int TechnicalFeasibilityReviewId { get; set; }
    public string ReviewNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Target Profile is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Profile")]
    public int ProfileId { get; set; }
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;

    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public string? DieName { get; set; }

    [Required(ErrorMessage = "Development Type is required")]
    [StringLength(30, ErrorMessage = "Development Type cannot exceed 30 characters")]
    public string DevelopmentType { get; set; } = "NEW_CUSTOM";

    [Required(ErrorMessage = "Requesting Engineer is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Engineer")]
    public int RequestedByUserId { get; set; }
    public string RequestedByUserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public DateTime? RequiredDate { get; set; }

    public string? DieBluePrintsImage { get; set; }
    public string? DieBluePrintsDocument { get; set; }
    public bool HasReadyForPreparation { get; set; } = false;

    [StringLength(2000, ErrorMessage = "Remarks cannot exceed 2000 characters")]
    public string? Remarks { get; set; }

    public string? RequestedCorrection { get; set; }

    public bool IsActive { get; set; } = true;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}
