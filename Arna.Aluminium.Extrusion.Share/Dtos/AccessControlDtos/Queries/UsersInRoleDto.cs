using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UsersInRoleDto
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;
    public string? PlantIds { get; set; } // Stores JSON array of IDs, e.g. "[1, 2]"
    public List<int> SelectedPlantIds { get; set; } = new();
    public List<string> AssignedPlantNames { get; set; } = new();
    public string PlantNamesDisplay { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
