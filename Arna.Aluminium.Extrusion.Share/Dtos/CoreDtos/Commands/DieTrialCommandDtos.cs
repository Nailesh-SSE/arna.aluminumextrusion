using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public record RecoverDieTrialDto(int Id, Guid Token, bool Restart, string Reason);

public class CreateDieTrialDto
{
    public string TrialNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int? DieId { get; set; }
    public int DiePreparationId { get; set; }
    public int TechnicalFeasibilityReviewId { get; set; }
    public int? LocationId { get; set; }
    public DateTime TrialDate { get; set; } = DateTime.UtcNow;
    public int PerformedByUserId { get; set; }
    public int ResultStatusId { get; set; }
    public int? RetestOfDieTrialId { get; set; }
    public bool CorrectionRequired { get; set; } = false;
    public bool DirectPreparationRequired { get; set; } = false;
    public bool RemakeRequired { get; set; } = false;
    public bool IsDieBroken { get; set; } = false;
    public bool HasPass { get; set; } = false;
    public bool HasBrock { get; set; } = false;
    public int? ReasonCodeId { get; set; }
    public string? AttachmentData { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateDieTrialDto
{
    public int Id { get; set; }
    public string TrialNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int? DieId { get; set; }
    public int DiePreparationId { get; set; }
    public int TechnicalFeasibilityReviewId { get; set; }
    public int? LocationId { get; set; }
    public DateTime TrialDate { get; set; }
    public int PerformedByUserId { get; set; }
    public int ResultStatusId { get; set; }
    public int? RetestOfDieTrialId { get; set; }
    public bool CorrectionRequired { get; set; } = false;
    public bool DirectPreparationRequired { get; set; } = false;
    public bool RemakeRequired { get; set; } = false;
    public bool IsDieBroken { get; set; } = false;
    public bool HasPass { get; set; } = false;
    public bool HasBrock { get; set; } = false;
    public int? ReasonCodeId { get; set; }
    public string? AttachmentData { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
