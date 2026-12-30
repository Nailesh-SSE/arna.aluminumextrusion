using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProductionBatch : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderItemId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TargetTemperId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int StatusId { get; set; }
    public int ItemId { get; set; }
    public decimal? RequiredLengthMm { get; set; }
}
