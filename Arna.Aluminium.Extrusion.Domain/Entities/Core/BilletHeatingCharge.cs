using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BilletHeatingCharge : BaseEntity
{
    public int? CompanyId { get; set; }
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
    public bool IsFinalConfirmation { get; set; } = false;
    public string? Remarks { get; set; }
    public int? ClaimedByUserId { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
