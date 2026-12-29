using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateGoodsReceiptDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string GoodsReceiptNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public DateTime ReceiptDateTime { get; set; } = DateTime.UtcNow;
    public string? PackingSlipNo { get; set; }
    public string? VehicleNumber { get; set; }
    public int StatusId { get; set; }
    public int? ReceivedByUserId { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
    public List<CreateGoodsReceiptItemDto> Items { get; set; } = new();
}

public class UpdateGoodsReceiptDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string GoodsReceiptNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public DateTime ReceiptDateTime { get; set; } = DateTime.UtcNow;
    public string? PackingSlipNo { get; set; }
    public string? VehicleNumber { get; set; }
    public int StatusId { get; set; }
    public int? ReceivedByUserId { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;
    public List<UpdateGoodsReceiptItemDto> Items { get; set; } = new();
}

public class CreateGoodsReceiptItemDto
{
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public int? AlloyId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal? ReceivedWeightKg { get; set; }
    public string? HeatNumber { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? LengthMm { get; set; }
    public int? WarehouseId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public int? DieId { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateGoodsReceiptItemDto
{
    public int Id { get; set; }
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public int? AlloyId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal? ReceivedWeightKg { get; set; }
    public string? HeatNumber { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? LengthMm { get; set; }
    public int? WarehouseId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public int? DieId { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

