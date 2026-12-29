using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class PackingTypeViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Packing Type Code is required")]
    [StringLength(30, ErrorMessage = "Packing Type Code cannot exceed 30 characters")]
    public string PackingTypeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Packing Type Name is required")]
    [StringLength(100, ErrorMessage = "Packing Type Name cannot exceed 100 characters")]
    public string PackingTypeName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
