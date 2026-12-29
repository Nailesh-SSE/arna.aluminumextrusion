using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProcessRouteStep : BaseEntity
{
    public int ProcessRouteMasterId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public int? MachineTypeId { get; set; }
    public int? MachineId { get; set; }
    public bool IsMandatory { get; set; } = true;
    public bool IsQualityGate { get; set; } = false;
    public int? QualityPlanCheckpointId { get; set; }
    public bool IsOutsourced { get; set; } = false;
    public decimal? SetupTimeMinutes { get; set; }
    public decimal? RunTimeMinutes { get; set; }
}
