using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

/// <summary>
/// Inward Quality Check entity (mapped to SQL table: InwardQualityCheck).
/// Used strictly for incoming raw material, inward die, and toolroom die inspections.
/// For Module 10 finished / post-production quality checks, see ProductionQualityCheck (SQL table: FinishQualityCheck).
/// </summary>
public class QualityCheck : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string CheckNo { get; set; } = string.Empty;
    public string CheckType { get; set; } = "INWARD_MATERIAL"; // INWARD_MATERIAL | INWARD_DIE | TOOLROOM_DIE
    public int? GoodsReceiptId { get; set; }
    public int? DiePreparationId { get; set; }
    public int? InspectorUserId { get; set; }
    public DateTime CheckDate { get; set; } = DateTime.UtcNow;
    public DateTime? InspectedDate { get; set; }
    public int StatusId { get; set; }
    public bool IsConditionalApproval { get; set; } = false;
    public string? CertificateNo { get; set; }
    public string? AttachmentData { get; set; }
    public string? Remarks { get; set; }
}
