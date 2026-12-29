using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class ItemViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Item Code is required")]
    [StringLength(100, ErrorMessage = "Item Code cannot exceed 100 characters")]
    public string ItemCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Item Name is required")]
    [StringLength(255, ErrorMessage = "Item Name cannot exceed 255 characters")]
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Base UOM is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM")]
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string UomName { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
    public string? CategoryCode { get; set; }
    public string? CategoryName { get; set; }

    [Required(ErrorMessage = "Item Type is required")]
    [StringLength(30, ErrorMessage = "Item Type cannot exceed 30 characters")]
    public string ItemType { get; set; } = "RAW_MATERIAL";

    public bool IsLotTracked { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public List<ItemPlantMappingViewModel> PlantMappings { get; set; } = new();

    public PackingMaterialViewModel? PackingDetail { get; set; }
}

public class ItemPlantMappingViewModel
{
    public int Id { get; set; }
    public int ItemId { get; set; }

    [Required(ErrorMessage = "Plant is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    public bool IsManufactured { get; set; }
    public bool IsPurchased { get; set; }
    public bool IsStocked { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class PackingMaterialViewModel
{
    public int Id { get; set; }
    public int ItemId { get; set; }

    [Range(0, 999999.999999, ErrorMessage = "Standard Tare Weight must be non-negative")]
    public decimal? StandardTareWeight { get; set; }

    public int? TareWeightUomId { get; set; }
    public string? TareWeightUomCode { get; set; }
    public string? TareWeightUomName { get; set; }

    public bool IsActive { get; set; } = true;
}
