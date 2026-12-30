using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class DieBluePrints : BaseEntity
{
    public string DevelopmentNo { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string? DieBluePrintsImage { get; set; }
    public int TechnicalFeasibilityReviewId { get; set; }
    public int ProfileId { get; set; }
    public int? DieId { get; set; }
    public string DevelopmentType { get; set; } = string.Empty;
    public int RequestedByUserId { get; set; }
    public int StatusId { get; set; }
    public DateTime? RequiredDate { get; set; }
    public string? Remarks { get; set; }
    public string? RequestedCorrection { get; set; }
    public bool HasReadyForPreparation { get; set; } = false;
    public string? DieBluePrintsDocument { get; set; }
}
