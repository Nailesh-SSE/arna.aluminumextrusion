using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CoolingLogDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public int ExtrusionRunId { get; set; }
    public string ExtrusionRunNo { get; set; } = string.Empty;
    public int? MachineId { get; set; }
    public string? MachineName { get; set; }
    public int OperatorUserId { get; set; }
    public string OperatorUserName { get; set; } = string.Empty;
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
    public bool IsFinalConfirmation { get; set; }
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
}

public class StretchingLogDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ExtrusionRunId { get; set; }
    public string ExtrusionRunNo { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public string MachineName { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public int OperatorUserId { get; set; }
    public string OperatorEmployeeName { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? InputLengthMm { get; set; }
    public decimal? OutputLengthMm { get; set; }
    public decimal? StretchPercent { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public bool IsFinalConfirmation { get; set; }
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
}
