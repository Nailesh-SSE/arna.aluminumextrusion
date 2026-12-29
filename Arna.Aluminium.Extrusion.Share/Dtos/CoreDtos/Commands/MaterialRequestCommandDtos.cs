using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateMaterialRequestDto
{
    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [StringLength(50, ErrorMessage = "Request number cannot exceed 50 characters.")]
    public string RequestNo { get; set; } = string.Empty;

    public int? ProductionOrderId { get; set; }

    public int RequestedByUserId { get; set; }

    [Required(ErrorMessage = "Request date is required.")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an indent status.")]
    public int StatusId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;

    public List<CreateMaterialRequestItemDto> Items { get; set; } = new();
}

public class UpdateMaterialRequestDto
{
    [Required(ErrorMessage = "Request identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid request identifier.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [StringLength(50, ErrorMessage = "Request number cannot exceed 50 characters.")]
    public string RequestNo { get; set; } = string.Empty;

    public int? ProductionOrderId { get; set; }

    public int RequestedByUserId { get; set; }

    [Required(ErrorMessage = "Request date is required.")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an indent status.")]
    public int StatusId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;

    public List<UpdateMaterialRequestItemDto> Items { get; set; } = new();
}

public class CreateMaterialRequestItemDto
{
    public int LineNo { get; set; }
    public int? ProductionOrderItemId { get; set; }
    public int? BillOfMaterialItemId { get; set; }

    [Required(ErrorMessage = "Item / Billet is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item/billet.")]
    public int ItemId { get; set; }

    public int? AlloyId { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Requested quantity must be greater than zero.")]
    public decimal? RequestedQuantity { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Requested weight must be greater than zero.")]
    public decimal? RequestedWeight { get; set; }

    public int? RequiredByProcessId { get; set; }
    public DateTime? RequiredByDate { get; set; }
    public int Priority { get; set; } = 1;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateMaterialRequestItemDto
{
    public int Id { get; set; }
    public int LineNo { get; set; }
    public int? ProductionOrderItemId { get; set; }
    public int? BillOfMaterialItemId { get; set; }

    [Required(ErrorMessage = "Item / Billet is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item/billet.")]
    public int ItemId { get; set; }

    public int? AlloyId { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Requested quantity must be greater than zero.")]
    public decimal? RequestedQuantity { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Requested weight must be greater than zero.")]
    public decimal? RequestedWeight { get; set; }

    public int? RequiredByProcessId { get; set; }
    public DateTime? RequiredByDate { get; set; }
    public int Priority { get; set; } = 1;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}
