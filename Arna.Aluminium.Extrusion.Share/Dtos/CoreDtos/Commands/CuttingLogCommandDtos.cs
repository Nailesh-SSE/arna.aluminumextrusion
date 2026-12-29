using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateCuttingLogDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOperationId { get; set; }
    public int MachineId { get; set; }
    public int? OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<CuttingLogItemCommandDto> Items { get; set; } = new();
}

public class UpdateCuttingLogDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOperationId { get; set; }
    public int MachineId { get; set; }
    public int? OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public bool IsFinalConfirmation { get; set; }
    public bool AllowShortageClosure { get; set; }
    public string? ShortageClosureReason { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public byte[]? RowVersion { get; set; }
    public List<CuttingLogItemCommandDto> Items { get; set; } = new();
}

public class CuttingLogItemCommandDto
{
    public int Id { get; set; }
    public int ProductionBatchId { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputLengthMm { get; set; }
    public decimal? OutputWeight { get; set; }
    public int NoOfPieces { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
}
