using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateProductionOrderDto
{
    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Manufacturing plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [StringLength(50, ErrorMessage = "Production order number cannot exceed 50 characters.")]
    public string ProductionOrderNo { get; set; } = string.Empty;

    public int? SalesOrderId { get; set; }

    [Required(ErrorMessage = "Order type is required.")]
    [StringLength(50, ErrorMessage = "Order type cannot exceed 50 characters.")]
    public string OrderType { get; set; } = "MAKE_TO_ORDER";

    public DateTime? PlannedStartDateTime { get; set; }
    public DateTime? PlannedFinishDateTime { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid status.")]
    public int StatusId { get; set; }

    public int? ReleasedByUserId { get; set; }
    public DateTime? ReleasedOn { get; set; }

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;

    public List<CreateProductionOrderItemDto> Items { get; set; } = new();
}

public class UpdateProductionOrderDto
{
    [Required(ErrorMessage = "Order identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid production order identifier.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Manufacturing plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [StringLength(50, ErrorMessage = "Production order number cannot exceed 50 characters.")]
    public string ProductionOrderNo { get; set; } = string.Empty;

    public int? SalesOrderId { get; set; }

    [Required(ErrorMessage = "Order type is required.")]
    [StringLength(50, ErrorMessage = "Order type cannot exceed 50 characters.")]
    public string OrderType { get; set; } = "MAKE_TO_ORDER";

    public DateTime? PlannedStartDateTime { get; set; }
    public DateTime? PlannedFinishDateTime { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid status.")]
    public int StatusId { get; set; }

    public int? ReleasedByUserId { get; set; }
    public DateTime? ReleasedOn { get; set; }

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;

    public List<UpdateProductionOrderItemDto> Items { get; set; } = new();
}

public class CreateProductionOrderItemDto
{
    public int LineNo { get; set; }
    public int? SalesOrderItemId { get; set; }

    [Required(ErrorMessage = "Item / Profile is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item/profile.")]
    public int ItemId { get; set; }

    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TemperId { get; set; }

    [Range(100.0, 15000.0, ErrorMessage = "Length must be between 100 mm and 15,000 mm.")]
    public decimal? RequiredLengthMm { get; set; }

    [Required(ErrorMessage = "Planned quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Planned quantity must be greater than zero.")]
    public decimal PlannedQuantity { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    [StringLength(50, ErrorMessage = "Drawing revision cannot exceed 50 characters.")]
    public string? DrawingRevision { get; set; }

    public int? ProfileRevisionNo { get; set; }
    public int? BOMId { get; set; }

    [Required(ErrorMessage = "Process Route is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Process Route.")]
    public int ProcessRouteId { get; set; }

    public int? TechnicalFeasibilityReviewId { get; set; }
    public int? DieId { get; set; }
    public int? FinishMasterId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateProductionOrderItemDto
{
    public int Id { get; set; }
    public int LineNo { get; set; }
    public int? SalesOrderItemId { get; set; }

    [Required(ErrorMessage = "Item / Profile is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item/profile.")]
    public int ItemId { get; set; }

    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TemperId { get; set; }

    [Range(100.0, 15000.0, ErrorMessage = "Length must be between 100 mm and 15,000 mm.")]
    public decimal? RequiredLengthMm { get; set; }

    [Required(ErrorMessage = "Planned quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Planned quantity must be greater than zero.")]
    public decimal PlannedQuantity { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    [StringLength(50, ErrorMessage = "Drawing revision cannot exceed 50 characters.")]
    public string? DrawingRevision { get; set; }

    public int? ProfileRevisionNo { get; set; }
    public int? BOMId { get; set; }

    [Required(ErrorMessage = "Process Route is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Process Route.")]
    public int ProcessRouteId { get; set; }

    public int? TechnicalFeasibilityReviewId { get; set; }
    public int? DieId { get; set; }
    public int? FinishMasterId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}
