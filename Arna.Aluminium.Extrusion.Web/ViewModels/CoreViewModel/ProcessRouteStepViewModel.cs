using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ProcessRouteStepViewModel
{
    public int Id { get; set; }

    public int ProcessRouteMasterId { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sequence number is required")]
    [Range(1, 9999, ErrorMessage = "Sequence number must be greater than 0")]
    public int SequenceNo { get; set; } = 10;

    [Required(ErrorMessage = "Manufacturing process is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid process")]
    public int ProcessId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessCategory { get; set; } = string.Empty;

    public int? MachineTypeId { get; set; }
    public string? MachineTypeName { get; set; }

    public int? MachineId { get; set; }
    public string? MachineCode { get; set; }
    public string? MachineName { get; set; }

    public bool IsMandatory { get; set; } = true;
    public bool IsQualityGate { get; set; } = false;
    public int? QualityPlanCheckpointId { get; set; }
    public bool IsOutsourced { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public string MachineDisplay
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(MachineName))
                return $"{MachineName} ({MachineCode})";
            if (!string.IsNullOrWhiteSpace(MachineTypeName))
                return $"Any {MachineTypeName}";
            return "Flexible / Manual";
        }
    }
}
