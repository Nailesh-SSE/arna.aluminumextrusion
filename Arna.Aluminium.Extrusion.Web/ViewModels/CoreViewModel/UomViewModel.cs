using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class UomViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "UOM Code is required")]
    [StringLength(20, ErrorMessage = "UOM Code cannot exceed 20 characters")]
    public string UomCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "UOM Name is required")]
    [StringLength(50, ErrorMessage = "UOM Name cannot exceed 50 characters")]
    public string UomName { get; set; } = string.Empty;

    [Required(ErrorMessage = "UOM Category is required")]
    [StringLength(30, ErrorMessage = "UOM Category cannot exceed 30 characters")]
    public string UomCategory { get; set; } = "WEIGHT";

    public bool IsBaseUnit { get; set; } = false;

    [Required(ErrorMessage = "Conversion Factor is required")]
    [Range(0.000001, 999999999, ErrorMessage = "Conversion factor must be greater than 0")]
    public decimal ConversionFactorToBase { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
