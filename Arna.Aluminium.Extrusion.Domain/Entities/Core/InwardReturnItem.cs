using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class InwardReturnItem : BaseEntity
{
    public int InwardReturnId { get; set; }
    public int LineNo { get; set; }
    public int? QualityCheckItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public decimal ReturnQuantity { get; set; }
    public decimal? ReturnWeightKg { get; set; }
    public int? ReasonCodeId { get; set; }
    public string? Remarks { get; set; }
}
