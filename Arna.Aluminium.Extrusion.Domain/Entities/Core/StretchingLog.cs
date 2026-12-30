using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class StretchingLog : BaseEntity
{
    public int? CompanyId { get; set; }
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
    public bool IsFinalConfirmation { get; set; } = false;
    public int? ClaimedByUserId { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
