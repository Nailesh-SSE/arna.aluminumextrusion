using System;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class StockBalanceViewModel
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationCode { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? RawMaterialLotId { get; set; }
    public string? LotNumber { get; set; }
    public string? HeatNumber { get; set; }
    public string? LotStatusCode { get; set; }
    public string? LotStatusName { get; set; }
    public decimal Quantity { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal ReservedQuantity { get; set; }
    public decimal? ReservedWeightKg { get; set; }
    public decimal AvailableQuantity => Quantity - ReservedQuantity;
    public decimal? AvailableWeightKg => (WeightKg ?? 0) - (ReservedWeightKg ?? 0);
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public DateTime LastMovementDate { get; set; }
    public int? MaterialRequestItemId { get; set; }
    public int? StatusId { get; set; }
    public bool IsActive { get; set; }
}

