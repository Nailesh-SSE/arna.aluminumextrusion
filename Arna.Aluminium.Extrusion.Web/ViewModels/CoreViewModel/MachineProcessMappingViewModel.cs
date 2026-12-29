using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class MachineProcessMappingViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Machine is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid machine")]
    public int MachineId { get; set; }
    public string MachineCode { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Process is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid process")]
    public int ProcessId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;

    public bool IsDefaultProcess { get; set; } = false;

    public bool IsActive { get; set; } = true;
}
