using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateDiePreparationDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int DieId { get; set; }
    public string PreparationNo { get; set; } = string.Empty;
    public int PreparedByUserId { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string PreparationType { get; set; } = "NEW_MANUFACTURE";
    public string? ProofReference { get; set; }
    public string? BreakdownReason { get; set; }
    public string? DieType { get; set; }
    public int CavityCount { get; set; } = 1;
    public bool SendToRepair { get; set; } = false;
    public bool HasReadyForTrial { get; set; } = false;
    public bool IsBrokenDuringWashing { get; set; } = false;
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateDiePreparationDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int DieId { get; set; }
    public string PreparationNo { get; set; } = string.Empty;
    public int PreparedByUserId { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string PreparationType { get; set; } = "NEW_MANUFACTURE";
    public string? ProofReference { get; set; }
    public string? BreakdownReason { get; set; }
    public string? DieType { get; set; }
    public int CavityCount { get; set; } = 1;
    public bool SendToRepair { get; set; } = false;
    public bool HasReadyForTrial { get; set; } = false;
    public bool IsBrokenDuringWashing { get; set; } = false;
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
