namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateRoleDto
{
    public int Id { get; set; }
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }
    public int? PlantId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
