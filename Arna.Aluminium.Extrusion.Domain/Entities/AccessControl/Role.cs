using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class Role : BaseEntity
{
    /// <summary>
    /// Associated Company for company-, branch-, or plant-level roles. Null indicates a system-wide global role.
    /// </summary>
    public int? CompanyId { get; set; }

    /// <summary>
    /// Associated Branch for branch- or plant-level roles. Null indicates a company-wide (or global) role.
    /// </summary>
    public int? BranchId { get; set; }

    /// <summary>
    /// Associated Plant for plant-level roles. Null indicates a branch-wide, company-wide, or global role.
    /// </summary>
    public int? PlantId { get; set; }

    public string RoleName { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
}
