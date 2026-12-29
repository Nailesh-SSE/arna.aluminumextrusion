using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class SalesOrderItemDto
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public string? OrderNo { get; set; }
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileDescription { get; set; }
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public int? TemperId { get; set; }
    public string? TemperCode { get; set; }
    public int? FinishMasterId { get; set; }
    public string? FinishCode { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public decimal OrderQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string? CustomerSpecification { get; set; }
    public string? Remarks { get; set; }
    public int StatusId { get; set; }
    public string? StatusCode { get; set; }
    public string? StatusName { get; set; }
    public string? DrawingRevision { get; set; }
    public string? DrawingDocumentPath { get; set; }
    public int? PieceCount { get; set; }
    public decimal? TheoreticalWeightPerPieceKg { get; set; }
    public decimal? TotalWeightKg { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    
    // Technical feasibility review summary if exists
    public int? TechnicalReviewId { get; set; }
    public string? TechnicalReviewNo { get; set; }
    public string? TechnicalReviewStatusCode { get; set; }
}

public class SalesOrderDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string OrderNo { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int ShipToAddressId { get; set; }
    public string? ShipToAddress { get; set; }
    public string? CustomerPONo { get; set; }
    public DateTime? CustomerPODate { get; set; }
    public string? PaymentTerms { get; set; }
    public string? DeliveryTerms { get; set; }
    public decimal? TolerancePercent { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? RequiredDeliveryDate { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<SalesOrderItemDto> Items { get; set; } = new();

    public int TotalLinesCount => Items?.Count ?? 0;
    public int PendingReviewLinesCount => Items?.Count(i => !i.TechnicalReviewId.HasValue || string.IsNullOrEmpty(i.TechnicalReviewStatusCode) || i.TechnicalReviewStatusCode.Equals("PENDING", StringComparison.OrdinalIgnoreCase) || i.TechnicalReviewStatusCode.Equals("TR_PENDING", StringComparison.OrdinalIgnoreCase)) ?? 0;
    public int ApprovedReviewLinesCount => Items?.Count(i => i.TechnicalReviewStatusCode == "PASS" || i.TechnicalReviewStatusCode == "TR_PASS") ?? 0;
}

public class SalesOrderPendingReviewItemDto
{
    public int SalesOrderItemId { get; set; }
    public int SalesOrderId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public int? TemperId { get; set; }
    public string? TemperCode { get; set; }
    public int? FinishMasterId { get; set; }
    public string? FinishCode { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public decimal OrderQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string? CustomerSpecification { get; set; }
    public string? DrawingRevision { get; set; }
    public string? DrawingDocumentPath { get; set; }
    public int? PieceCount { get; set; }
    public decimal? TotalWeightKg { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? RequiredDeliveryDate { get; set; }
    public int OrderItemStatusId { get; set; }
    public string OrderItemStatusCode { get; set; } = string.Empty;
    public int? TechnicalReviewId { get; set; }
    public string? TechnicalReviewNo { get; set; }
    public string? TechnicalReviewStatusCode { get; set; }
    public DateTime? TechnicalReviewDate { get; set; }
    public string? TechnicalReport { get; set; }
    public int? RequiredBOMId { get; set; }
    public string? RequiredBOMCode { get; set; }
    public int? RequiredDieId { get; set; }
    public string? RequiredDieCode { get; set; }
    public bool IsDieActive { get; set; }
    public bool IsBOMApproved { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}