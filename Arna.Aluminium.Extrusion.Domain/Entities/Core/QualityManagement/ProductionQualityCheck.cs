using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

/// <summary>
/// Dedicated Module 10 Quality Check table for prepared / in-process / post-production material
/// (WIP, Ageing, Surface Finishing, Rework, Die Trial) — strictly separate from Inward QC (QualityCheck).
/// </summary>
public class ProductionQualityCheck : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string CheckNo { get; set; } = string.Empty;
    public string SubjectType { get; set; } = "WIP"; // WIP | AGEING | FINISH | REWORK | DIE
    public int? QualityPlanCheckpointId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int? WIPBatchId { get; set; }
    public int? AgeingBatchItemId { get; set; }
    public int? SurfaceTreatmentOrderId { get; set; }
    public int? SurfaceTreatmentItemId { get; set; }
    public int? ReworkResultId { get; set; }
    public int? DieTrialId { get; set; }
    public decimal? InspectedQuantity { get; set; }
    public decimal? InspectedWeight { get; set; }
    public int? UomId { get; set; }
    public int? InspectorUserId { get; set; }
    public DateTime CheckDate { get; set; } = DateTime.UtcNow;
    public DateTime? InspectedDate { get; set; }
    public string? OverallResult { get; set; } // PASS | FAIL | HOLD | CONDITIONAL
    public int StatusId { get; set; }
    public bool IsConditionalApproval { get; set; }
    public string? Remarks { get; set; }
    public Guid RequestKey { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
