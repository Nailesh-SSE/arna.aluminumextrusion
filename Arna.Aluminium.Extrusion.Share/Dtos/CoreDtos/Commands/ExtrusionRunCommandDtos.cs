using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateExtrusionRunDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string RunNo { get; set; } = string.Empty;
    public int PressMachineId { get; set; }
    public int DieId { get; set; }
    public int? OperatorUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int StatusId { get; set; }
    public int ProductionOperationId { get; set; }
    public decimal? PressBilletDiameter { get; set; }
    public decimal? BilletLengthMm { get; set; }
    public decimal? PressExitTemperature { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<ExtrusionRunItemCommandDto> Items { get; set; } = new();
    public List<ExtrusionRunParameterCommandDto> Parameters { get; set; } = new();
}

public class UpdateExtrusionRunDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string RunNo { get; set; } = string.Empty;
    public int PressMachineId { get; set; }
    public int DieId { get; set; }
    public int? OperatorUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int StatusId { get; set; }
    public int ProductionOperationId { get; set; }
    public decimal? PressBilletDiameter { get; set; }
    public decimal? BilletLengthMm { get; set; }
    public decimal? PressExitTemperature { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public byte[]? RowVersion { get; set; }
    public List<ExtrusionRunItemCommandDto> Items { get; set; } = new();
    public List<ExtrusionRunParameterCommandDto> Parameters { get; set; } = new();
}

public class ExtrusionRunItemCommandDto
{
    public int Id { get; set; }
    public int BilletHeatingChargeItemId { get; set; }
    public int SequenceNo { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public decimal? ButtScrapWeight { get; set; }
    public int StatusId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ExtrusionRunParameterCommandDto
{
    public int Id { get; set; }
    public int UomId { get; set; }
    public string ParameterCode { get; set; } = string.Empty;
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
    public DateTime RecordedOn { get; set; } = DateTime.UtcNow;
    public int? RecordedByUserId { get; set; }
    public bool IsActive { get; set; } = true;
}
