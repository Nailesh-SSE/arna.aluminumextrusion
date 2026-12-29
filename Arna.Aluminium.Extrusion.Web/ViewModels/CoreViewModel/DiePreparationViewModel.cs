using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class DiePreparationViewModel
{
    public int Id { get; set; }
    public bool IsBrokenDuringWashing { get; set; } = false;

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Die is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Die")]
    public int DieId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string DieName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Preparation Number is required")]
    [StringLength(50, ErrorMessage = "Preparation Number cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\-_/]+$", ErrorMessage = "Preparation Number contains invalid characters")]
    public string PreparationNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Responsible Technician/Engineer is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid technician/engineer")]
    public int PreparedByUserId { get; set; }
    public string PreparedByUserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Work Description is required")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "Work Description must be between 5 and 2000 characters")]
    public string WorkDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start Date is required")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Preparation Type is required")]
    [StringLength(30, ErrorMessage = "Preparation Type cannot exceed 30 characters")]
    public string PreparationType { get; set; } = "NEW_MANUFACTURE";

    [StringLength(500, ErrorMessage = "Proof Reference cannot exceed 500 characters")]
    public string? ProofReference { get; set; }

    [StringLength(2000, ErrorMessage = "Breakdown Reason cannot exceed 2000 characters")]
    public string? BreakdownReason { get; set; }

    [StringLength(50, ErrorMessage = "Die Type cannot exceed 50 characters")]
    public string? DieType { get; set; }

    [Required(ErrorMessage = "Cavity Count is required")]
    [Range(1, 100, ErrorMessage = "Cavity Count must be between 1 and 100")]
    public int CavityCount { get; set; } = 1;

    public bool HasReadyForTrial { get; set; } = false;
    public string? BlueprintImage { get; set; }
    public string? BlueprintDocument { get; set; }
    public string? BlueprintNo { get; set; }

    public bool SendToRepair { get; set; } = false;

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}
