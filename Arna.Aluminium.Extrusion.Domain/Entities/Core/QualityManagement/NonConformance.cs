using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class NonConformance : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string NCRNo { get; set; } = string.Empty;
    public int? RawMaterialLotId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int? QualityCheckId { get; set; }
    public int? ProcessId { get; set; }
    public int ReasonCodeId { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string? Disposition { get; set; }
    public int StatusId { get; set; }
    public int RaisedByUserId { get; set; }
    public int? WIPBatchId { get; set; }
    public decimal? AffectedQuantity { get; set; }
    public int? UomId { get; set; }
    public decimal? AffectedWeight { get; set; }
    public int? ProductionRejectionId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
