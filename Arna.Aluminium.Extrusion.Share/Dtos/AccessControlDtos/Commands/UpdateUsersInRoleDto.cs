using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateUsersInRoleDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? CompanyId { get; set; }
    public int BranchId { get; set; } = 1;
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;
    public List<int> SelectedPlantIds { get; set; } = new();
    public string? PlantIds { get; set; } // JSON string "[1, 2]"
    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
