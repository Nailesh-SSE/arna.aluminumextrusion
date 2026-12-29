using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionOrderStockAvailabilityDto
{
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public bool IsSufficient { get; set; }
    public decimal TotalRequiredQuantity { get; set; }
    public decimal TotalAvailableQuantity { get; set; }
    public decimal TotalShortageQuantity { get; set; }
    public List<ProductionOrderItemStockCheckDto> Items { get; set; } = new();
}

public class ProductionOrderItemStockCheckDto
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal RequiredQuantity { get; set; }
    public decimal AvailableQuantity { get; set; }
    public decimal ShortageQuantity { get; set; }
    public bool IsSufficient => ShortageQuantity <= 0;
}
