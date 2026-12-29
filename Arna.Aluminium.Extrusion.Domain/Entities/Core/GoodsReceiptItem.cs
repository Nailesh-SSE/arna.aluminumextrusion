using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class GoodsReceiptItem : BaseEntity
{
    public int GoodsReceiptId { get; set; }
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public int? AlloyId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal? ReceivedWeightKg { get; set; }
    public string? HeatNumber { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? LengthMm { get; set; }
    public int? WarehouseId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public int? DieId { get; set; }
    public string? Remarks { get; set; }
}

