using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class BillOfMaterialItemViewModel
{
    public int Id { get; set; }
    public int BillOfMaterialId { get; set; }

    [Required(ErrorMessage = "Line number is required")]
    [Range(1, 9999, ErrorMessage = "Line number must be greater than zero")]
    public int LineNo { get; set; } = 1;

    [Required(ErrorMessage = "Component Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a component item")]
    public int ComponentItemId { get; set; }
    public string ComponentItemCode { get; set; } = string.Empty;
    public string ComponentItemName { get; set; } = string.Empty;

    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }

    [Required(ErrorMessage = "Quantity per Base is required")]
    [Range(0.0001, 10000000, ErrorMessage = "Quantity per base must be greater than zero")]
    public decimal QuantityPerBase { get; set; } = 1m;

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Scrap percentage must be between 0 and 100")]
    public decimal ScrapPercent { get; set; } = 0m;

    public int? IssueStageProcessId { get; set; }
    public string? IssueStageProcessName { get; set; }

    public bool IsRequired { get; set; } = true;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class BOMDieAssignmentViewModel
{
    public int Id { get; set; }
    public int BillOfMaterialId { get; set; }

    [Required(ErrorMessage = "Die is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a die")]
    public int DieId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string? DieDescription { get; set; }

    [Required(ErrorMessage = "Priority number is required")]
    [Range(1, 100, ErrorMessage = "Priority must be between 1 and 100")]
    public int PriorityNo { get; set; } = 1;

    [Required(ErrorMessage = "Effective start date is required")]
    public DateTime EffectiveFrom { get; set; } = DateTime.Today;

    public DateTime? EffectiveTo { get; set; }

    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class BillOfMaterialViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "BOM Code is required")]
    [StringLength(50, ErrorMessage = "BOM Code cannot exceed 50 characters")]
    public string BOMCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "BOM Name is required")]
    [StringLength(150, ErrorMessage = "BOM Name cannot exceed 150 characters")]
    public string BOMName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parent Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a parent item")]
    public int ParentItemId { get; set; }
    public string ParentItemCode { get; set; } = string.Empty;
    public string ParentItemName { get; set; } = string.Empty;

    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }

    [Required(ErrorMessage = "Version number is required")]
    [Range(1, 999, ErrorMessage = "Version number must be at least 1")]
    public int VersionNo { get; set; } = 1;

    [Required(ErrorMessage = "Base quantity is required")]
    [Range(0.001, 10000000, ErrorMessage = "Base quantity must be greater than zero")]
    public decimal BaseQuantity { get; set; } = 1000m;

    [Required(ErrorMessage = "Base UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a base UOM")]
    public int BaseUomId { get; set; }
    public string BaseUomCode { get; set; } = string.Empty;

    public int? ProcessRouteId { get; set; }
    public string? ProcessRouteCode { get; set; }
    public string? ProcessRouteName { get; set; }

    [Required(ErrorMessage = "Effective start date is required")]
    public DateTime EffectiveFrom { get; set; } = DateTime.Today;

    public DateTime? EffectiveTo { get; set; }

    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public List<BillOfMaterialItemViewModel> Items { get; set; } = new();
    public List<BOMDieAssignmentViewModel> DieAssignments { get; set; } = new();
}
