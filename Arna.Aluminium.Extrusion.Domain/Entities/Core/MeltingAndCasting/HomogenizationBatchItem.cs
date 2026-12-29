using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class HomogenizationBatchItem : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int HomogenizationBatchId { get; set; }
    public int CastingBatchId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int? WarehouseLocationId { get; set; }
    public decimal? OutputWeight { get; set; }
    public decimal? LossWeight { get; set; }
    public int? OutputLotId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
