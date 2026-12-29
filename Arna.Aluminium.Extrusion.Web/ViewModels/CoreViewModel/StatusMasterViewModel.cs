using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class StatusMasterViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status Code is required")]
    [StringLength(30, ErrorMessage = "Status Code cannot exceed 30 characters")]
    public string StatusCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status Name is required")]
    [StringLength(100, ErrorMessage = "Status Name cannot exceed 100 characters")]
    public string StatusName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status Group is required")]
    [StringLength(50, ErrorMessage = "Status Group cannot exceed 50 characters")]
    public string StatusGroup { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
