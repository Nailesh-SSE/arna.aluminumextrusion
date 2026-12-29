using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CuttingLogDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public string MachineName { get; set; } = string.Empty;
    public int? OperatorUserId { get; set; }
    public string? OperatorUserName { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? RequiredLengthMm { get; set; }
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
    public List<CuttingLogItemDto> Items { get; set; } = new();
}

public class CuttingLogItemDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int CuttingLogId { get; set; }
    public int ProductionBatchId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public decimal? InputWeight { get; set; }
    public decimal? OutputLengthMm { get; set; }
    public decimal? OutputWeight { get; set; }
    public int NoOfPieces { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}
