using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionOrderItemDto
{
    public int Id { get; set; }
    public int ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }
    public int LineNo { get; set; }
    public int? SalesOrderItemId { get; set; }
    public string? SalesOrderNo { get; set; }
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
    public decimal? RequiredLengthMm { get; set; }
    public decimal PlannedQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public string? DrawingRevision { get; set; }
    public int? ProfileRevisionNo { get; set; }
    public int? BOMId { get; set; }
    public string? BOMNo { get; set; }
    public int ProcessRouteId { get; set; }
    public string? ProcessRouteName { get; set; }
    public int? TechnicalFeasibilityReviewId { get; set; }
    public string? TechnicalReviewNo { get; set; }
    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public int? FinishMasterId { get; set; }
    public string? FinishCode { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class ProductionOrderDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string ProductionOrderNo { get; set; } = string.Empty;
    public int? SalesOrderId { get; set; }
    public string? SalesOrderNo { get; set; }
    public string OrderType { get; set; } = "MAKE_TO_ORDER";
    public DateTime? PlannedStartDateTime { get; set; }
    public DateTime? PlannedFinishDateTime { get; set; }
    public DateTime? ActualStartDateTime { get; set; }
    public DateTime? ActualFinishDateTime { get; set; }
    public string? ScheduleStatus { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int? ReleasedByUserId { get; set; }
    public string? ReleasedByUserName { get; set; }
    public DateTime? ReleasedOn { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<ProductionOrderItemDto> Items { get; set; } = new();
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}