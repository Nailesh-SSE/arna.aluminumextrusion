using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class DieTrialViewModel
{
    public System.Guid? RecoveryToken { get; set; }
    public int Id { get; set; }

    [Required(ErrorMessage = "Trial Number is required")]
    [StringLength(50, ErrorMessage = "Trial Number cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\-_/]+$", ErrorMessage = "Trial Number contains invalid characters")]
    public string TrialNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public string? DieName { get; set; }

    [Required(ErrorMessage = "Die Preparation batch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Die Preparation record")]
    public int DiePreparationId { get; set; }
    public string PreparationNo { get; set; } = string.Empty;

    public int TechnicalFeasibilityReviewId { get; set; }
    public string ReviewNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Storage Location is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a storage location")]
    public int? LocationId { get; set; }
    public string? LocationCode { get; set; }
    public string? LocationName { get; set; }

    public int? ReasonCodeId { get; set; }
    public string? ReasonName { get; set; }
    public string? AttachmentData { get; set; }

    [Required(ErrorMessage = "Trial Date is required")]
    public DateTime TrialDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Conducting Engineer/Operator is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Engineer or Operator")]
    public int PerformedByUserId { get; set; }
    public string PerformedByUserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Result Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Result Status")]
    public int ResultStatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public int? RetestOfDieTrialId { get; set; }
    public string? RetestOfTrialNo { get; set; }

    public bool CorrectionRequired { get; set; } = false;
    public bool DirectPreparationRequired { get; set; } = false;
    public bool RemakeRequired { get; set; } = false;
    public bool IsDieBroken { get; set; } = false;
    public bool HasPass { get; set; } = false;
    public bool HasBrock { get; set; } = false;

    [StringLength(2000, ErrorMessage = "Remarks cannot exceed 2000 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}
