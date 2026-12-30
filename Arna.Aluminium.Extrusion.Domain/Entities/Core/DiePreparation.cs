using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class DiePreparation : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int DieId { get; set; }
    public string PreparationNo { get; set; } = string.Empty;
    public int PreparedByUserId { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
    public string PreparationType { get; set; } = string.Empty;
    public string? ProofReference { get; set; }
    public int StatusId { get; set; }
    public string? BreakdownReason { get; set; }
    public string? DieType { get; set; }
    public int CavityCount { get; set; } = 1;
    public bool HasReadyForTrial { get; set; } = false;
    public bool IsBrokenDuringWashing { get; set; } = false;
}
