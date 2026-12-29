using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateStockBalanceDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int WarehouseId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public int ItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal ReservedQuantity { get; set; } = 0;
    public decimal? ReservedWeightKg { get; set; } = 0;
    public int UomId { get; set; }
    public DateTime LastMovementDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
}

public class UpdateStockBalanceDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int WarehouseId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public int ItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal ReservedQuantity { get; set; }
    public decimal? ReservedWeightKg { get; set; }
    public int UomId { get; set; }
    public DateTime LastMovementDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;
}

public class StockAdjustmentDto
{
    public int Id { get; set; }
    public decimal AdjustedQuantity { get; set; }
    public decimal? AdjustedWeightKg { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int UpdatedBy { get; set; } = 1;
}

