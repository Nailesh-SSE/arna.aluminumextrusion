using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ProductionOrderItemViewModel
{
    public int Id { get; set; }
    public int ProductionOrderId { get; set; }
    public int LineNo { get; set; } = 1;
    public int? SalesOrderItemId { get; set; }
    public string? SalesOrderNo { get; set; }

    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an item")]
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }

    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }

    public int? TemperId { get; set; }
    public string? TemperCode { get; set; }

    [Range(0.001, 100000, ErrorMessage = "Required length must be greater than zero")]
    public decimal? RequiredLengthMm { get; set; }

    [Required(ErrorMessage = "Planned quantity is required")]
    [Range(0.001, 10000000, ErrorMessage = "Planned quantity must be greater than zero")]
    public decimal PlannedQuantity { get; set; } = 100m;

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Manufacturing route is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a route")]
    public int ProcessRouteId { get; set; }
    public string? ProcessRouteName { get; set; }

    public int? BOMId { get; set; }
    public string? BOMNo { get; set; }

    public int? DieId { get; set; }
    public string? DieCode { get; set; }

    public int? FinishMasterId { get; set; }
    public string? FinishCode { get; set; }

    public int? TechnicalFeasibilityReviewId { get; set; }
    public string? TechnicalReviewNo { get; set; }

    [StringLength(50, ErrorMessage = "Drawing Revision cannot exceed 50 characters")]
    public string? DrawingRevision { get; set; }
    public int? ProfileRevisionNo { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class ProductionOrderViewModel : IValidatableObject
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

    [StringLength(50, ErrorMessage = "Production Order Number cannot exceed 50 characters")]
    public string ProductionOrderNo { get; set; } = string.Empty;

    public int? SalesOrderId { get; set; }
    public string? SalesOrderNo { get; set; }

    [Required(ErrorMessage = "Order Type is required")]
    public string OrderType { get; set; } = "MAKE_TO_ORDER";

    public DateTime? PlannedStartDateTime { get; set; } = DateTime.UtcNow;
    public DateTime? PlannedFinishDateTime { get; set; } = DateTime.UtcNow.AddDays(7);

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public int? ReleasedByUserId { get; set; }
    public string? ReleasedByUserName { get; set; }
    public DateTime? ReleasedOn { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public DateTime CreatedOn { get; set; }

    public List<ProductionOrderItemViewModel> Items { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Id == 0 && PlannedStartDateTime.HasValue && PlannedStartDateTime.Value.Date < DateTime.Today)
        {
            yield return new ValidationResult("Planned start date cannot be in the past. Please select today or a future date.", new[] { nameof(PlannedStartDateTime) });
        }

        if (Id == 0 && PlannedFinishDateTime.HasValue && PlannedFinishDateTime.Value.Date < DateTime.Today)
        {
            yield return new ValidationResult("Planned finish date cannot be in the past. Please select today or a future date.", new[] { nameof(PlannedFinishDateTime) });
        }

        if (PlannedStartDateTime.HasValue && PlannedFinishDateTime.HasValue && PlannedFinishDateTime.Value.Date < PlannedStartDateTime.Value.Date)
        {
            yield return new ValidationResult("Planned finish date must be on or after planned start date.", new[] { nameof(PlannedFinishDateTime) });
        }
    }
}

