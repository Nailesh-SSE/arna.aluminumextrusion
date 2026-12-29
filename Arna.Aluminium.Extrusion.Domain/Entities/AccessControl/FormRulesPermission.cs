using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class FormRulesPermission : BaseEntity
{
    public int FormRulesId { get; set; }
    public int FormId { get; set; }
    public int RoleId { get; set; }
    public bool IsAllowRules { get; set; } = true;
}
