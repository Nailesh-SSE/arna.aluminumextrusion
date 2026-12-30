using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class CuttingLog : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOperationId { get; set; }
    public int MachineId { get; set; }
    public int? OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public bool IsFinalConfirmation { get; set; } = false;
    public string? Remarks { get; set; }
    public int? ClaimedByUserId { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
