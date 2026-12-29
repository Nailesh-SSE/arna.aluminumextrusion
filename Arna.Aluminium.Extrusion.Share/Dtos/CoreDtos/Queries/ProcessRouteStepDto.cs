namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProcessRouteStepDto
{
    public int Id { get; set; }
    public int ProcessRouteMasterId { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int? MachineTypeId { get; set; }
    public string? MachineTypeName { get; set; }
    public int? MachineId { get; set; }
    public string? MachineCode { get; set; }
    public string? MachineName { get; set; }
    public bool IsMandatory { get; set; }
    public bool IsQualityGate { get; set; }
    public int? QualityPlanCheckpointId { get; set; }
    public bool IsOutsourced { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
