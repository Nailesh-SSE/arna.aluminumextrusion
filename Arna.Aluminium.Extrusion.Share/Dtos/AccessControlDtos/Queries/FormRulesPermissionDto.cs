namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class FormRulesPermissionDto
{
    public int Id { get; set; }
    public int FormRulesId { get; set; }
    public int FormId { get; set; }
    public int RoleId { get; set; }
    public bool IsAllowRules { get; set; }
    public bool IsActive { get; set; } = true;
}
