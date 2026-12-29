using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityCheckItem : BaseEntity
{
    public int QualityCheckId { get; set; }
    public int LineNo { get; set; }
    public int? GoodsReceiptItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public decimal SampledQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
    public decimal? AcceptedWeightKg { get; set; }
    public decimal? RejectedWeightKg { get; set; }
    public int StatusId { get; set; }
    public int? ReasonCodeId { get; set; }
    public string Disposition { get; set; } = "PENDING"; // PENDING | ACCEPT_TO_STOCK | PARTIAL_ACCEPT_AND_RETURN | RETURN_TO_VENDOR | SCRAP | DIE_REWORK
    public bool IsReleasedToStock { get; set; } = false;
    public string? Remarks { get; set; }
}
