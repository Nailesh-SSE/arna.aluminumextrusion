using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class GoodsReceiptItemViewModel
{
    public int Id { get; set; }
    public int GoodsReceiptId { get; set; }
    public int LineNo { get; set; } = 1;

    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an item")]
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemType { get; set; } = "RAW_MATERIAL";

    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public int? DieId { get; set; }
    public string? DieCode { get; set; }

    [Required(ErrorMessage = "Received Quantity is required")]
    [Range(0.001, 10000000, ErrorMessage = "Received quantity must be greater than zero")]
    public decimal ReceivedQuantity { get; set; } = 1m;

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    public decimal? ReceivedWeightKg { get; set; }

    [StringLength(50, ErrorMessage = "Heat number cannot exceed 50 characters")]
    public string? HeatNumber { get; set; }

    public decimal? DiameterMm { get; set; }

    public decimal? LengthMm { get; set; }

    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }

    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationCode { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class GoodsReceiptViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a branch")]
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a plant")]
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Goods Receipt Number cannot exceed 50 characters")]
    public string GoodsReceiptNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Supplier is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a supplier")]
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Receipt date is required")]
    public DateTime ReceiptDateTime { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Supplier delivery / packing slip number is required")]
    [StringLength(50, ErrorMessage = "Packing slip number cannot exceed 50 characters")]
    public string? PackingSlipNo { get; set; }

    [Required(ErrorMessage = "Vehicle number is required")]
    [StringLength(30, ErrorMessage = "Vehicle number cannot exceed 30 characters")]
    public string? VehicleNumber { get; set; }

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public int? ReceivedByUserId { get; set; }
    public string? ReceivedByUserName { get; set; }
    public int? QualityCheckId { get; set; }
    public string? CheckNo { get; set; }
    public string? QaStatusCode { get; set; }
    public string? QaStatusName { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; }

    public List<GoodsReceiptItemViewModel> Items { get; set; } = new();
}

