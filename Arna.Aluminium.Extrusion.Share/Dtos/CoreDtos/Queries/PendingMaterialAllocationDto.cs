using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class PendingMaterialAllocationDto
{
    public int MaterialRequestId { get; set; }
    public string RequestNo { get; set; } = string.Empty;
    public int MaterialRequestItemId { get; set; }
    public int LineNo { get; set; }
    public int? ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public decimal RequestedQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal? RequestedWeight { get; set; }
    public decimal AlreadyReservedQuantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public decimal AvailableStockQuantity { get; set; }
    public bool HasSufficientStock => AvailableStockQuantity >= RemainingQuantity;
    public decimal ShortageQuantity => Math.Max(0m, RemainingQuantity - AvailableStockQuantity);
    public DateTime? RequiredByDate { get; set; }
    public string? Remarks { get; set; }
}
