using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class AgeingPlanItem : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int AgeingPlanId { get; set; }
    public int ProductionBatchId { get; set; }
    public int? TemperId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal PlannedWeight { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
