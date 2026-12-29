using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class PackingMaterialUsage : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public int PackingMaterialId { get; set; }
    public int StockBalanceId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal? Weight { get; set; }
    public Guid RequestKey { get; set; }
    public int? ReversalOfUsageId { get; set; }
}
