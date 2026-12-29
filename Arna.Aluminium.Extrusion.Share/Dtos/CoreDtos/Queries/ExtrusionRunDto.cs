using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ExtrusionRunDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string RunNo { get; set; } = string.Empty;
    public int PressMachineId { get; set; }
    public string PressMachineCode { get; set; } = string.Empty;
    public string PressMachineName { get; set; } = string.Empty;
    public int DieId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string DieName { get; set; } = string.Empty;
    public int? OperatorUserId { get; set; }
    public string? OperatorUserName { get; set; }
    public int? SupervisorUserId { get; set; }
    public string? SupervisorUserName { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public decimal? PressBilletDiameter { get; set; }
    public decimal? BilletLengthMm { get; set; }
    public decimal? PressExitTemperature { get; set; }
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
    public List<ExtrusionRunItemDto> Items { get; set; } = new();
    public List<ExtrusionRunParameterDto> Parameters { get; set; } = new();
}

public class ExtrusionRunItemDto
{
    public int Id { get; set; }
    public int ExtrusionRunId { get; set; }
    public int BilletHeatingChargeItemId { get; set; }
    public string ChargeItemLabel { get; set; } = string.Empty;
    public int SequenceNo { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public decimal? ButtScrapWeight { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}

public class ExtrusionRunParameterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ExtrusionRunId { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string ParameterCode { get; set; } = string.Empty;
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
    public DateTime RecordedOn { get; set; }
    public int? RecordedByUserId { get; set; }
    public string? RecordedByUserName { get; set; }
    public bool IsActive { get; set; }
}
