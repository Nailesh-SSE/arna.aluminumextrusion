using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateBilletHeatingChargeDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ChargeNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int MaterialIssueId { get; set; }
    public int FurnaceMachineId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int OperatorUserId { get; set; }
    public decimal? TargetTemperature { get; set; }
    public decimal? ActualTemperature { get; set; }
    public decimal? TargetSoakTimeMinutes { get; set; }
    public decimal? ActualSoakTimeMinutes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal ChargeWeight { get; set; }
    public int ChargeWeightUomId { get; set; }
    public int StatusId { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<BilletHeatingChargeItemCommandDto> Items { get; set; } = new();
}

public class UpdateBilletHeatingChargeDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ChargeNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int MaterialIssueId { get; set; }
    public int FurnaceMachineId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int OperatorUserId { get; set; }
    public decimal? TargetTemperature { get; set; }
    public decimal? ActualTemperature { get; set; }
    public decimal? TargetSoakTimeMinutes { get; set; }
    public decimal? ActualSoakTimeMinutes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal ChargeWeight { get; set; }
    public int ChargeWeightUomId { get; set; }
    public int StatusId { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public byte[]? RowVersion { get; set; }
    public List<BilletHeatingChargeItemCommandDto> Items { get; set; } = new();
}

public class BilletHeatingChargeItemCommandDto
{
    public int Id { get; set; }
    public int MaterialIssueItemId { get; set; }
    public int RawMaterialLotId { get; set; }
    public decimal AllocatedQuantity { get; set; }
    public int AllocatedUomId { get; set; }
    public decimal HeatedQuantity { get; set; }
    public int HeatedUomId { get; set; }
    public int NoOfBillets { get; set; }
    public decimal? BilletDiameter { get; set; }
    public decimal? BilletLength { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
}
