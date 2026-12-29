using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BilletHeatingChargeItem : BaseEntity
{
    public int BilletHeatingChargeId { get; set; }
    public int MaterialIssueItemId { get; set; }
    public int RawMaterialLotId { get; set; }
    public decimal AllocatedQuantity { get; set; }
    public int AllocatedUomId { get; set; }
    public decimal HeatedQuantity { get; set; }
    public int HeatedUomId { get; set; }
    public int NoOfBillets { get; set; }
    public decimal? BilletDiameter { get; set; }
    public decimal? BilletLength { get; set; }
    public string? Remarks { get; set; }
}
