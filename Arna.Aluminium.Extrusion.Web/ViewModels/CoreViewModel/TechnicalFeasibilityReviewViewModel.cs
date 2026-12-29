using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class TechnicalFeasibilityReviewViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sales order line is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a sales order line")]
    public int SalesOrderItemId { get; set; }

    public int SalesOrderId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int OrderLineNo { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderedItemCode { get; set; } = string.Empty;
    public string OrderedItemName { get; set; } = string.Empty;
    public string? OrderedProfileCode { get; set; }
    public int? ConfirmedProfileId { get; set; }
    public string? ProfileName { get; set; }

    // Sales Order Line Customer Requirements Reference
    public string? CustomerSpecification { get; set; }
    public string? DrawingRevision { get; set; }
    public string? DrawingDocumentPath { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public decimal OrderQuantity { get; set; }
    public string? UomCode { get; set; }
    public int? PieceCount { get; set; }
    public decimal? TheoreticalWeightPerPieceKg { get; set; }
    public decimal? TotalWeightKg { get; set; }
    public string? OrderedAlloyCode { get; set; }
    public string? OrderedTemperCode { get; set; }
    public string? OrderedFinishCode { get; set; }

    [Required(ErrorMessage = "Review Number is required")]
    [StringLength(50, ErrorMessage = "Review Number cannot exceed 50 characters")]
    public string ReviewNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reviewing User is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select the reviewing user")]
    public int ReviewedByEmployeeId { get; set; }
    public string ReviewedByEmployeeName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Review Date is required")]
    public DateTime ReviewDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Feasibility Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a feasibility decision status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public string? TechnicalReport { get; set; }

    public int? RequiredAlloyId { get; set; }
    public string? RequiredAlloyCode { get; set; }

    public int? RequiredTemperId { get; set; }
    public string? RequiredTemperCode { get; set; }

    public int? RequiredDieId { get; set; }
    public string? RequiredDieCode { get; set; }

    public int? RequiredBOMId { get; set; }
    public string? RequiredBOMCode { get; set; }

    public int? RequiredProcessRouteId { get; set; }
    public string? RequiredProcessRouteCode { get; set; }

    public int? RequiredFinishMasterId { get; set; }
    public string? RequiredFinishCode { get; set; }

    public bool NewCustomProfileRequired { get; set; } = false;
    public bool NewCustomDieRequired { get; set; } = false;

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters")]
    public string? Remarks { get; set; }

    [StringLength(260, ErrorMessage = "Document path cannot exceed 260 characters")]
    public string? ReportDocumentPath { get; set; }

    public bool IsActive { get; set; } = true;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}
