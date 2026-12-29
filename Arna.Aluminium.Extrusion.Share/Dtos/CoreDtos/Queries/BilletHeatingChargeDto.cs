using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class BilletHeatingChargeDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string ChargeNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public int? ProductionOperationId { get; set; }
    public int MaterialIssueId { get; set; }
    public string MaterialIssueNo { get; set; } = string.Empty;
    public int FurnaceMachineId { get; set; }
    public string FurnaceMachineCode { get; set; } = string.Empty;
    public string FurnaceMachineName { get; set; } = string.Empty;
    public int? SupervisorUserId { get; set; }
    public string? SupervisorUserName { get; set; }
    public int OperatorUserId { get; set; }
    public string OperatorUserName { get; set; } = string.Empty;
    public decimal? TargetTemperature { get; set; }
    public decimal? ActualTemperature { get; set; }
    public decimal? TargetSoakTimeMinutes { get; set; }
    public decimal? ActualSoakTimeMinutes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal ChargeWeight { get; set; }
    public int ChargeWeightUomId { get; set; }
    public string ChargeWeightUomCode { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool IsFinalConfirmation { get; set; }
    public string? Remarks { get; set; }
    public int? ClaimedByUserId { get; set; }
    public string? ClaimedByUserName { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<BilletHeatingChargeItemDto> Items { get; set; } = new();
}

public class BilletHeatingChargeItemDto
{
    public int Id { get; set; }
    public int BilletHeatingChargeId { get; set; }
    public int MaterialIssueItemId { get; set; }
    public int RawMaterialLotId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public decimal AllocatedQuantity { get; set; }
    public int AllocatedUomId { get; set; }
    public string AllocatedUomCode { get; set; } = string.Empty;
    public decimal HeatedQuantity { get; set; }
    public int HeatedUomId { get; set; }
    public string HeatedUomCode { get; set; } = string.Empty;
    public int NoOfBillets { get; set; }
    public decimal? BilletDiameter { get; set; }
    public decimal? BilletLength { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}
