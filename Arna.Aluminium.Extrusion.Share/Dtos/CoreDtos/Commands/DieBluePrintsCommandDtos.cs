using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateDieBluePrintsDto
{
    public string DevelopmentNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string? DieBluePrintsImage { get; set; }
    public int? TechnicalFeasibilityReviewId { get; set; }
    public int ProfileId { get; set; }
    public int? DieId { get; set; }
    public string DevelopmentType { get; set; } = "NEW_CUSTOM";
    public int RequestedByUserId { get; set; }
    public int StatusId { get; set; }
    public DateTime? RequiredDate { get; set; }
    public string? Remarks { get; set; }
    public string? RequestedCorrection { get; set; }
    public bool HasReadyForPreparation { get; set; } = false;
    public string? DieBluePrintsDocument { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateDieBluePrintsDto
{
    public int Id { get; set; }
    public string DevelopmentNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string? DieBluePrintsImage { get; set; }
    public int? TechnicalFeasibilityReviewId { get; set; }
    public int ProfileId { get; set; }
    public int? DieId { get; set; }
    public string DevelopmentType { get; set; } = "NEW_CUSTOM";
    public int RequestedByUserId { get; set; }
    public int StatusId { get; set; }
    public DateTime? RequiredDate { get; set; }
    public string? Remarks { get; set; }
    public string? RequestedCorrection { get; set; }
    public bool HasReadyForPreparation { get; set; } = false;
    public string? DieBluePrintsDocument { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
