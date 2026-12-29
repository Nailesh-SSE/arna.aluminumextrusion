using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProductionOrderItem : BaseEntity
{
    public int ProductionOrderId { get; set; }
    public int LineNo { get; set; }
    public int? SalesOrderItemId { get; set; }
    public int ItemId { get; set; }
    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TemperId { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public decimal PlannedQuantity { get; set; }
    public int UomId { get; set; }
    public string? Remarks { get; set; }
    public string? DrawingRevision { get; set; }
    public int? ProfileRevisionNo { get; set; }
    public int? BOMId { get; set; }
    public int ProcessRouteId { get; set; }
    public int? TechnicalFeasibilityReviewId { get; set; }
    public int? DieId { get; set; }
    public int? FinishMasterId { get; set; }
}

