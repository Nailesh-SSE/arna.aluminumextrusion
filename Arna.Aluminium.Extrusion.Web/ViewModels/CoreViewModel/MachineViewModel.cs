using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class MachineViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Machine Type is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid machine type")]
    public int MachineTypeId { get; set; }
    public string MachineTypeCode { get; set; } = string.Empty;
    public string MachineTypeName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Machine Code is required")]
    [StringLength(50, ErrorMessage = "Machine Code cannot exceed 50 characters")]
    public string MachineCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Machine Name is required")]
    [StringLength(100, ErrorMessage = "Machine Name cannot exceed 100 characters")]
    public string MachineName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Status is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid status")]
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
