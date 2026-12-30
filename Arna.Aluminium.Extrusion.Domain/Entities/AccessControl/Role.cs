using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class Role : BaseEntity
{
    /// <summary>
    /// Associated branch for branch-specific roles. Null indicates a system-wide global role.
    /// </summary>
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }

    public string RoleName { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
}
