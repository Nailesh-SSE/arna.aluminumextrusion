using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class SalesOrderItem : BaseEntity
{
    public int SalesOrderId { get; set; }
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TemperId { get; set; }
    public int? FinishMasterId { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public decimal OrderQuantity { get; set; }
    public int UomId { get; set; }
    public string? CustomerSpecification { get; set; }
    public string? Remarks { get; set; }
    public int StatusId { get; set; }
    public string? DrawingRevision { get; set; }
    public string? DrawingDocumentPath { get; set; }
    public int? PieceCount { get; set; }
    public decimal? TheoreticalWeightPerPieceKg { get; set; }
    public decimal? TotalWeightKg { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
}
