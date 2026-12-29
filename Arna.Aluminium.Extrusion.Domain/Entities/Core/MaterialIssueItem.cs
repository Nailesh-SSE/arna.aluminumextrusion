using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MaterialIssueItem : BaseEntity
{
    public int MaterialIssueId { get; set; }
    public int LineNo { get; set; }
    public int? MaterialRequestItemId { get; set; }
    public int ItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public int WarehouseId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal? IssuedWeightKg { get; set; }
    public int UomId { get; set; }
    public string? Remarks { get; set; }
}

