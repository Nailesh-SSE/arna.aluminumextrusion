using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionBatchDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ProductionOrderItemId { get; set; }
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public int LineNo { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public int? TargetTemperId { get; set; }
    public string? TemperCode { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal? RequiredLengthMm { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
