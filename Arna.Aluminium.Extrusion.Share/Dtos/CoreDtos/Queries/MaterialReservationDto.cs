using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class MaterialReservationDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public int MaterialRequestItemId { get; set; }
    public int MaterialRequestId { get; set; }
    public string RequestNo { get; set; } = string.Empty;
    public int? ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? RawMaterialLotId { get; set; }
    public string? LotNumber { get; set; }
    public string? HeatNumber { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal ReservedQuantity { get; set; }
    public decimal? ReservedWeightKg { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}