namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class SaveFormPermissionDto
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int SessionId { get; set; }
    public Dictionary<string, Dictionary<string, bool>> FormRules { get; set; } = new();
}
