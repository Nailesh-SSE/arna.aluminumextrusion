using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class DiePreparationDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int DieId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string DieName { get; set; } = string.Empty;
    public string PreparationNo { get; set; } = string.Empty;
    public int PreparedByUserId { get; set; }
    public string PreparedByUserName { get; set; } = string.Empty;
    public string WorkDescription { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string PreparationType { get; set; } = string.Empty;
    public string? ProofReference { get; set; }
    public string? BreakdownReason { get; set; }
    public string? DieType { get; set; }
    public int CavityCount { get; set; } = 1;
    public bool HasReadyForTrial { get; set; }
    public bool IsBrokenDuringWashing { get; set; }
    public string? BlueprintImage { get; set; }
    public string? BlueprintDocument { get; set; }
    public string? BlueprintNo { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}