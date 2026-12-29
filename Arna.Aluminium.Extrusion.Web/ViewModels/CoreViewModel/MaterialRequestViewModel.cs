using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class MaterialRequestItemViewModel
{
    public int Id { get; set; }
    public int MaterialRequestId { get; set; }
    public int LineNo { get; set; } = 1;

    public int? ProductionOrderItemId { get; set; }
    public int? BillOfMaterialItemId { get; set; }

    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an item")]
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }

    [Required(ErrorMessage = "Requested Quantity is required")]
    [Range(0.001, 10000000, ErrorMessage = "Requested quantity must be greater than zero")]
    public decimal? RequestedQuantity { get; set; } = 1m;

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    [Range(0, 10000000, ErrorMessage = "Requested weight must be non-negative")]
    public decimal? RequestedWeight { get; set; }

    public int? RequiredByProcessId { get; set; }
    public string? RequiredByProcessName { get; set; }

    public DateTime? RequiredByDate { get; set; }

    [Required(ErrorMessage = "Priority is required")]
    [Range(1, 100, ErrorMessage = "Priority must be at least 1")]
    public int Priority { get; set; } = 1;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class MaterialRequestViewModel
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

    [StringLength(50, ErrorMessage = "Request number cannot exceed 50 characters")]
    public string RequestNo { get; set; } = string.Empty;

    public int? ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }

    [Required(ErrorMessage = "Requester is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a user")]
    public int RequestedByUserId { get; set; }
    public string? RequestedByUserName { get; set; }

    [Required(ErrorMessage = "Request date is required")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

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

    public List<MaterialRequestItemViewModel> Items { get; set; } = new();
}

