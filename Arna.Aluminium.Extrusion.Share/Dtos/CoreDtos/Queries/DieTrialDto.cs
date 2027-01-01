using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class DieTrialDto
{
    public System.Guid? RecoveryToken { get; set; }
    public int Id { get; set; }
    public string TrialNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public string? DieName { get; set; }
    public int DiePreparationId { get; set; }
    public string PreparationNo { get; set; } = string.Empty;
    public int TechnicalFeasibilityReviewId { get; set; }
    public string ReviewNo { get; set; } = string.Empty;
    public int? LocationId { get; set; }
    public string? LocationCode { get; set; }
    public string? LocationName { get; set; }
    public DateTime TrialDate { get; set; }
    public int PerformedByUserId { get; set; }
    public string PerformedByUserName { get; set; } = string.Empty;
    public int ResultStatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int? RetestOfDieTrialId { get; set; }
    public string? RetestOfTrialNo { get; set; }
    public bool CorrectionRequired { get; set; }
    public bool DirectPreparationRequired { get; set; }
    public bool RemakeRequired { get; set; }
    public bool IsDieBroken { get; set; }
    public bool HasPass { get; set; }
    public bool HasBrock { get; set; }
    public int? ReasonCodeId { get; set; }
    public string? ReasonCode { get; set; }
    public string? ReasonName { get; set; }
    public string? AttachmentData { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}