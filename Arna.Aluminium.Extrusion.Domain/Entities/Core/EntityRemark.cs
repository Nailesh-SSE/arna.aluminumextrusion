using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

/// <summary>
/// Append-only centralised remark log tracking user remarks with Company, Branch, and Plant context.
/// </summary>
public class EntityRemark : BaseEntity
{
    public string RemarkText { get; set; } = string.Empty;
    public int UserId { get; set; }

    /// <summary>
    /// Snapshot of the Company associated with the branch when the remark was logged,
    /// ensuring historical remarks remain accurate even if a branch is later reassigned.
    /// </summary>
    public int? CompanyId { get; set; }

    public int BranchId { get; set; }
    public int? PlantId { get; set; }

    /// <summary>Logical ERP module name (e.g. SalesOrder, ProductionOrder, MaterialIssue, QualityCheck).</summary>
    public string ModuleName { get; set; } = string.Empty;

    /// <summary>Entity/table name the remark belongs to (e.g. SalesOrder, ProductionOrder).</summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>Primary key ID of the related record.</summary>
    public int EntityId { get; set; }

    /// <summary>Human-readable reference number of the related record (e.g. SO-2026-0042, GRN-0012).</summary>
    public string? EntityReferenceNo { get; set; }

    /// <summary>Classification (e.g. GENERAL, APPROVAL, REJECTION, CORRECTION, HOLD, SYSTEM).</summary>
    public string RemarkType { get; set; } = "GENERAL";
}
