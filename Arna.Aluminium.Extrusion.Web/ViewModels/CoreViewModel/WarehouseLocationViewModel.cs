using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class WarehouseLocationViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Warehouse is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid warehouse")]
    public int WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location Code is required")]
    [StringLength(30, ErrorMessage = "Location Code cannot exceed 30 characters")]
    public string LocationCode { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Location Name cannot exceed 100 characters")]
    public string? LocationName { get; set; }

    [StringLength(30, ErrorMessage = "Location Type cannot exceed 30 characters")]
    public string? LocationType { get; set; } = "RACK";

    public bool IsActive { get; set; } = true;
}
