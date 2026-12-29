using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Category Image path cannot exceed 500 characters")]
    public string? CategoryImage { get; set; }

    [Required(ErrorMessage = "Category Code is required")]
    [StringLength(30, ErrorMessage = "Category Code cannot exceed 30 characters")]
    public string CategoryCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category Name is required")]
    [StringLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
    public string CategoryName { get; set; } = string.Empty;

    public int? ParentId { get; set; }
    public string? ParentCategoryName { get; set; }

    public bool IsActive { get; set; } = true;
}
