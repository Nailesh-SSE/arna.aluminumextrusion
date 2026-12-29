using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateProductionOutputDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ProductionOperationId { get; set; }
    public int? OperatorUserId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime OutputDateTime { get; set; } = DateTime.UtcNow;
    public int? WarehouseLocationId { get; set; }
    public int StatusId { get; set; }
    public bool IsFinalConfirmation { get; set; } = true;
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateProductionOutputDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ProductionOperationId { get; set; }
    public int? OperatorUserId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime OutputDateTime { get; set; }
    public int? WarehouseLocationId { get; set; }
    public int StatusId { get; set; }
    public bool IsFinalConfirmation { get; set; } = true;
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public decimal? RejectedQuantity { get; set; }
    public decimal? RejectedWeight { get; set; }
    public int? ReasonCodeId { get; set; }
    public string? DispositionType { get; set; }
    public string? RejectionRemarks { get; set; }
}

public class CreateProductionRejectionDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int ProductionOperationId { get; set; }
    public int? OperatorUserId { get; set; }
    public int ReasonCodeId { get; set; }
    public decimal RejectedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal RejectedWeight { get; set; }
    public DateTime RejectionDateTime { get; set; } = DateTime.UtcNow;
    public string DispositionType { get; set; } = "SCRAP";
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateProductionRejectionDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int ProductionOperationId { get; set; }
    public int? OperatorUserId { get; set; }
    public int ReasonCodeId { get; set; }
    public decimal RejectedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal RejectedWeight { get; set; }
    public DateTime RejectionDateTime { get; set; }
    public string DispositionType { get; set; } = "SCRAP";
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
