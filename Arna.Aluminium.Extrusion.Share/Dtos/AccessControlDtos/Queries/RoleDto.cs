namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class RoleDto
{
    public int Id { get; set; }
    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public bool IsGlobalRole => !BranchId.HasValue || BranchId.Value <= 0;
    public string RoleName { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
    public bool IsActive { get; set; } = true;
}
