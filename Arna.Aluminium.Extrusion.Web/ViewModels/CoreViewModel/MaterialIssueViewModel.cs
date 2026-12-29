using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class MaterialIssueItemViewModel
{
    public int Id { get; set; }
    public int MaterialIssueId { get; set; }
    public int LineNo { get; set; } = 1;

    public int? MaterialRequestItemId { get; set; }

    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an item")]
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    public int? RawMaterialLotId { get; set; }
    public string? LotNumber { get; set; }
    public string? HeatNumber { get; set; }

    [Required(ErrorMessage = "Warehouse is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a warehouse")]
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;

    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationCode { get; set; }

    [Required(ErrorMessage = "Issued Quantity is required")]
    [Range(0.001, 10000000, ErrorMessage = "Issued quantity must be greater than zero")]
    public decimal IssuedQuantity { get; set; } = 1m;

    public decimal? IssuedWeightKg { get; set; }

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class MaterialIssueViewModel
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

    [StringLength(50, ErrorMessage = "Issue Number cannot exceed 50 characters")]
    public string IssueNo { get; set; } = string.Empty;

    public int? MaterialRequestId { get; set; }
    public string? MaterialRequestNo { get; set; }

    public int? ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }

    [Required(ErrorMessage = "Issuer is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a user")]
    public int IssuedByUserId { get; set; }
    public string? IssuedByUserName { get; set; }

    [Required(ErrorMessage = "Issue date is required")]
    public DateTime IssueDateTime { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public DateTime CreatedOn { get; set; }

    public List<MaterialIssueItemViewModel> Items { get; set; } = new();
}

