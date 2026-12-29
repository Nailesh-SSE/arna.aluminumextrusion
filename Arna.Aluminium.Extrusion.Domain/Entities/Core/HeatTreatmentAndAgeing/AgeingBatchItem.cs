using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class AgeingBatchItem : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int AgeingBatchId { get; set; }
    public int ProductionBatchId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public decimal ChargeQuantity { get; set; }
    public decimal ChargeWeight { get; set; }
    public int? TemperId { get; set; }
    public int AgeingPlanItemId { get; set; }
    public int UomId { get; set; }
    public decimal? OutputQuantity { get; set; }
    public decimal? OutputWeight { get; set; }
    public int? OutputWIPBatchId { get; set; }
    public int? ProductionRejectionId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
