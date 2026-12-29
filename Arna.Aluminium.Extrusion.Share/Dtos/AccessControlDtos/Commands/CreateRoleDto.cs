namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class CreateRoleDto
{
    public int? BranchId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}
