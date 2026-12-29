using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class GoodsReceiptItemDto
{
    public int Id { get; set; }
    public int GoodsReceiptId { get; set; }
    public string? GoodsReceiptNo { get; set; }
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal? ReceivedWeightKg { get; set; }
    public string? HeatNumber { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? LengthMm { get; set; }
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationCode { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class GoodsReceiptDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string GoodsReceiptNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime ReceiptDateTime { get; set; }
    public string? PackingSlipNo { get; set; }
    public string? VehicleNumber { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int? ReceivedByUserId { get; set; }
    public string? ReceivedByUserName { get; set; }
    public int? QualityCheckId { get; set; }
    public string? CheckNo { get; set; }
    public string? QaStatusCode { get; set; }
    public string? QaStatusName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<GoodsReceiptItemDto> Items { get; set; } = new();
}

