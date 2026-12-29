using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class SalesOrderItemViewModel
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }

    [Required(ErrorMessage = "Line number is required")]
    [Range(1, 9999, ErrorMessage = "Line number must be greater than zero")]
    public int LineNo { get; set; } = 1;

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

    public int? FinishMasterId { get; set; }
    public string? FinishCode { get; set; }

    public decimal? RequiredLengthMm { get; set; }

    [Required(ErrorMessage = "Order Quantity is required")]
    [Range(0.001, 10000000, ErrorMessage = "Quantity must be greater than zero")]
    public decimal OrderQuantity { get; set; } = 1m;

    [Required(ErrorMessage = "UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Specification cannot exceed 500 characters")]
    public string? CustomerSpecification { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public int StatusId { get; set; }
    public string? StatusCode { get; set; }
    public string? StatusName { get; set; }

    [StringLength(50, ErrorMessage = "Drawing revision cannot exceed 50 characters")]
    public string? DrawingRevision { get; set; }

    [StringLength(260, ErrorMessage = "Drawing document path cannot exceed 260 characters")]
    public string? DrawingDocumentPath { get; set; }

    public int? PieceCount { get; set; }
    public decimal? TheoreticalWeightPerPieceKg { get; set; }
    public decimal? TotalWeightKg { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;

    // Feasibility status badge
    public int? TechnicalReviewId { get; set; }
    public string? TechnicalReviewNo { get; set; }
    public string? TechnicalReviewStatusCode { get; set; }
}

public class SalesOrderViewModel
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

    [Required(ErrorMessage = "Order Number is required")]
    [StringLength(50, ErrorMessage = "Order Number cannot exceed 50 characters")]
    public string OrderNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a customer")]
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Delivery Address is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a delivery address")]
    public int ShipToAddressId { get; set; }
    public string? ShipToAddress { get; set; }

    [StringLength(50, ErrorMessage = "Customer PO No cannot exceed 50 characters")]
    public string? CustomerPONo { get; set; }

    public DateTime? CustomerPODate { get; set; }

    [StringLength(100, ErrorMessage = "Payment terms cannot exceed 100 characters")]
    public string? PaymentTerms { get; set; }

    [StringLength(100, ErrorMessage = "Delivery terms cannot exceed 100 characters")]
    public string? DeliveryTerms { get; set; }

    [Range(0, 100, ErrorMessage = "Tolerance must be between 0 and 100%")]
    public decimal? TolerancePercent { get; set; } = 5m;

    private decimal? _subTotal;
    public decimal SubTotal
    {
        get => _subTotal ?? (Items != null && Items.Any(i => !i.IsDelete) ? Items.Where(i => !i.IsDelete).Sum(i => i.LineTotal - i.TaxAmount) : 0);
        set => _subTotal = value;
    }

    private decimal? _taxAmount;
    public decimal TaxAmount
    {
        get => _taxAmount ?? (Items != null && Items.Any(i => !i.IsDelete) ? Items.Where(i => !i.IsDelete).Sum(i => i.TaxAmount) : 0);
        set => _taxAmount = value;
    }

    private decimal? _grandTotal;
    public decimal GrandTotal
    {
        get => _grandTotal ?? (SubTotal + TaxAmount);
        set => _grandTotal = value;
    }

    [Required(ErrorMessage = "Order Date is required")]
    public DateTime OrderDate { get; set; } = DateTime.Today;

    public DateTime? RequiredDeliveryDate { get; set; }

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

    public List<SalesOrderItemViewModel> Items { get; set; } = new();

    // Technical Review Summary Helpers
    public int TotalLinesCount => Items?.Count ?? 0;
    public int PendingReviewLinesCount => Items?.Count(i => !i.TechnicalReviewId.HasValue || string.IsNullOrEmpty(i.TechnicalReviewStatusCode) || i.TechnicalReviewStatusCode.Equals("PENDING", StringComparison.OrdinalIgnoreCase) || i.TechnicalReviewStatusCode.Equals("TR_PENDING", StringComparison.OrdinalIgnoreCase)) ?? 0;
    public int ApprovedReviewLinesCount => Items?.Count(i => i.TechnicalReviewStatusCode == "TR_PASS" || i.TechnicalReviewStatusCode == "PASS") ?? 0;
    public bool HasPendingReview => TotalLinesCount > 0 && PendingReviewLinesCount > 0;
    public bool IsAllReviewApproved => TotalLinesCount > 0 && PendingReviewLinesCount == 0 && ApprovedReviewLinesCount == TotalLinesCount;
}
