using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateMaterialIssueDto
{
    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [StringLength(50, ErrorMessage = "Issue slip number cannot exceed 50 characters.")]
    public string IssueNo { get; set; } = string.Empty;

    public int? MaterialRequestId { get; set; }
    public int? ProductionOrderId { get; set; }
    public int IssuedByUserId { get; set; }

    [Required(ErrorMessage = "Issue date and time is required.")]
    public DateTime IssueDateTime { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an issue status.")]
    public int StatusId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;

    public List<CreateMaterialIssueItemDto> Items { get; set; } = new();
}

public class UpdateMaterialIssueDto
{
    [Required(ErrorMessage = "Issue identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid issue identifier.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [StringLength(50, ErrorMessage = "Issue slip number cannot exceed 50 characters.")]
    public string IssueNo { get; set; } = string.Empty;

    public int? MaterialRequestId { get; set; }
    public int? ProductionOrderId { get; set; }
    public int IssuedByUserId { get; set; }

    [Required(ErrorMessage = "Issue date and time is required.")]
    public DateTime IssueDateTime { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an issue status.")]
    public int StatusId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;

    public List<UpdateMaterialIssueItemDto> Items { get; set; } = new();
}

public class CreateMaterialIssueItemDto
{
    public int LineNo { get; set; }
    public int? MaterialRequestItemId { get; set; }

    [Required(ErrorMessage = "Item / Billet is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an item/billet.")]
    public int ItemId { get; set; }

    public int? RawMaterialLotId { get; set; }

    [Required(ErrorMessage = "Source warehouse is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a source warehouse.")]
    public int WarehouseId { get; set; }

    public int? WarehouseLocationId { get; set; }

    [Required(ErrorMessage = "Issued quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Issued quantity must be greater than zero.")]
    public decimal IssuedQuantity { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Issued weight must be greater than zero.")]
    public decimal? IssuedWeightKg { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateMaterialIssueItemDto
{
    public int Id { get; set; }
    public int LineNo { get; set; }
    public int? MaterialRequestItemId { get; set; }

    [Required(ErrorMessage = "Item / Billet is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an item/billet.")]
    public int ItemId { get; set; }

    public int? RawMaterialLotId { get; set; }

    [Required(ErrorMessage = "Source warehouse is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a source warehouse.")]
    public int WarehouseId { get; set; }

    public int? WarehouseLocationId { get; set; }

    [Required(ErrorMessage = "Issued quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Issued quantity must be greater than zero.")]
    public decimal IssuedQuantity { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Issued weight must be greater than zero.")]
    public decimal? IssuedWeightKg { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}
