using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class StockBalance : BaseEntity
{
    public int? CompanyId { get; set; }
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

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}

