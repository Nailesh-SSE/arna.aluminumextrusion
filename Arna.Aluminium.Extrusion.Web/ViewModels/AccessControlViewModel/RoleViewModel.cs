using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class RoleViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Role Name is required")]
    [StringLength(100, ErrorMessage = "Role Name cannot exceed 100 characters")]
    public string RoleName { get; set; } = string.Empty;

    public string RoleDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role Level is required")]
    [Range(1, 100, ErrorMessage = "Role Level must be between 1 and 100")]
    public int RoleLevel { get; set; } = 3;

    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public bool IsGlobalRole => !BranchId.HasValue || BranchId.Value <= 0;
    public bool IsActive { get; set; } = true;
}
