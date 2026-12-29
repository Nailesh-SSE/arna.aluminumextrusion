using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class DieBluePrintsDto
{
    public int Id { get; set; }
    public string DevelopmentNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string? DieBluePrintsImage { get; set; }
    public int TechnicalFeasibilityReviewId { get; set; }
    public string ReviewNo { get; set; } = string.Empty;
    public int ProfileId { get; set; }
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public string? DieName { get; set; }
    public string DevelopmentType { get; set; } = string.Empty;
    public int RequestedByUserId { get; set; }
    public string RequestedByUserName { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public DateTime? RequiredDate { get; set; }
    public string? Remarks { get; set; }
    public string? RequestedCorrection { get; set; }
    public bool HasReadyForPreparation { get; set; }
    public string? DieBluePrintsDocument { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}