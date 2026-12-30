using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class CoolingLog : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOperationId { get; set; }
    public int ExtrusionRunId { get; set; }
    public int? ExtrusionRunItemId { get; set; }
    public int? MachineId { get; set; }
    public int OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? CoolingMethod { get; set; }
    public decimal? InputTemperature { get; set; }
    public decimal? OutputTemperature { get; set; }
    public string? CoolingMedium { get; set; }
    public string? Remarks { get; set; }
    public decimal? TargetCoolingExitTemperature { get; set; }
    public decimal? TargetCoolingRate { get; set; } 
    public decimal? ActualCoolingRate { get; set; }
    public decimal? FlowRate { get; set; }
    public decimal? CooledWeight { get; set; }
    public bool IsFinalConfirmation { get; set; } = false;
    public int? ClaimedByUserId { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
