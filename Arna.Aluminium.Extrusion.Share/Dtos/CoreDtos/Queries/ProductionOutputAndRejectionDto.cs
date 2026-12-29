using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionOutputDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ProductionBatchId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public int? OperatorUserId { get; set; }
    public string? OperatorUserName { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public DateTime OutputDateTime { get; set; }
    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationName { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class ProductionRejectionDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int? ProductionBatchId { get; set; }
    public string? BatchNo { get; set; }
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public int? OperatorUserId { get; set; }
    public string? OperatorUserName { get; set; }
    public int ReasonCodeId { get; set; }
    public string ReasonCode { get; set; } = string.Empty;
    public string ReasonName { get; set; } = string.Empty;
    public decimal RejectedQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal RejectedWeight { get; set; }
    public DateTime RejectionDateTime { get; set; }
    public string DispositionType { get; set; } = "SCRAP";
    public string? Remarks { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
