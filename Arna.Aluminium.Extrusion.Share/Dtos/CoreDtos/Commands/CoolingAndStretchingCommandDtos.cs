using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateCoolingLogDto
{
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
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateCoolingLogDto
{
    public int Id { get; set; }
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
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class CreateStretchingLogDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ExtrusionRunId { get; set; }
    public int MachineId { get; set; }
    public int ProductionOperationId { get; set; }
    public int OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? InputLengthMm { get; set; }
    public decimal? OutputLengthMm { get; set; }
    public decimal? StretchPercent { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateStretchingLogDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ExtrusionRunId { get; set; }
    public int MachineId { get; set; }
    public int ProductionOperationId { get; set; }
    public int OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? InputLengthMm { get; set; }
    public decimal? OutputLengthMm { get; set; }
    public decimal? StretchPercent { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public byte[]? RowVersion { get; set; }
}
