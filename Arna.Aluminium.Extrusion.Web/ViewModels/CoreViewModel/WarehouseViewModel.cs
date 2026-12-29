using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class WarehouseViewModel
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

    [Required(ErrorMessage = "Warehouse Code is required")]
    [StringLength(30, ErrorMessage = "Warehouse Code cannot exceed 30 characters")]
    public string WarehouseCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Warehouse Name is required")]
    [StringLength(100, ErrorMessage = "Warehouse Name cannot exceed 100 characters")]
    public string WarehouseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Warehouse Type is required")]
    [StringLength(30, ErrorMessage = "Warehouse Type cannot exceed 30 characters")]
    public string WarehouseType { get; set; } = "RAW_MATERIAL";

    public bool IsActive { get; set; } = true;

    public int LocationCount { get; set; }
    public List<WarehouseLocationItemViewModel> Locations { get; set; } = new();
}

public class WarehouseLocationItemViewModel
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "Location Code is required")]
    [StringLength(30, ErrorMessage = "Location Code cannot exceed 30 characters")]
    public string LocationCode { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Location Name/Address cannot exceed 100 characters")]
    public string? LocationName { get; set; }

    [StringLength(30, ErrorMessage = "Location Type cannot exceed 30 characters")]
    public string LocationType { get; set; } = "RACK";

    public bool IsActive { get; set; } = true;
}
