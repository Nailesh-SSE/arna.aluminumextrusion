using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class TechnicalFeasibilityReviewDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int SalesOrderItemId { get; set; }
    public int SalesOrderId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int OrderLineNo { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderedItemCode { get; set; } = string.Empty;
    public string OrderedItemName { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public string? ProfileName { get; set; }
    public string? OrderedProfileCode { get; set; }
    public string ReviewNo { get; set; } = string.Empty;
    public int ReviewedByEmployeeId { get; set; }
    public string ReviewedByEmployeeName { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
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
    public bool NewCustomProfileRequired { get; set; }
    public bool NewCustomDieRequired { get; set; }
    public string? Remarks { get; set; }
    public string? ReportDocumentPath { get; set; }

    // Sales Order Line Customer Requirements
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

    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}