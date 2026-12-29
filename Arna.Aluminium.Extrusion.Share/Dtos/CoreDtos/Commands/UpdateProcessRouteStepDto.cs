namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateProcessRouteStepDto
{
    public int Id { get; set; }
    public int ProcessRouteMasterId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public int? MachineTypeId { get; set; }
    public int? MachineId { get; set; }
    public bool IsMandatory { get; set; } = true;
    public bool IsQualityGate { get; set; }
    public int? QualityPlanCheckpointId { get; set; }
    public bool IsOutsourced { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
