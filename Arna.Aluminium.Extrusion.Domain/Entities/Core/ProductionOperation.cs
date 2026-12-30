using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProductionOperation : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderItemId { get; set; }
    public int ProcessRouteStepId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public int? MachineId { get; set; }
    public int StatusId { get; set; }
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    public DateTime? ActualStart { get; set; }
    public DateTime? ActualEnd { get; set; }
    public string? ScheduleStatus { get; set; }
    public int? VarianceMinutes { get; set; }
    public string? StartScheduleStatus { get; set; }
    public string? FinishScheduleStatus { get; set; }
    public int? StartVarianceMinutes { get; set; }
    public int? FinishVarianceMinutes { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
