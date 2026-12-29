using Arna.Aluminium.Extrusion.Share.Enums;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class UsersInRoleViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "User selection is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a user")]
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role selection is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a role")]
    public int RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public int? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Branch selection is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    public AccessScope AccessScope { get; set; } = AccessScope.Branch;
    public List<int> SelectedPlantIds { get; set; } = new();
    public string? PlantIds { get; set; }
    public string PlantNamesDisplay { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
