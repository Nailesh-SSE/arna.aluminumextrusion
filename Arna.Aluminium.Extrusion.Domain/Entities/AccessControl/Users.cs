using System.ComponentModel.DataAnnotations.Schema;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class Users : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public bool IsLoginAllowed { get; set; } = true;
    public int UserTypeId { get; set; }
    public string? UserType { get; set; }

    /// <summary>
    /// Indicates whether the user has global administrative access across all branches.
    /// </summary>
    public bool IsGlobal { get; set; } = false;

    /// <summary>
    /// Associated Company for Company-level users managing multiple branches.
    /// </summary>
    public int? CompanyId { get; set; }

    /// <summary>
    /// Associated branch for branch-specific users.
    /// </summary>
    public int? BranchId { get; set; }

    /// <summary>
    /// Default or primary plant assigned to this user.
    /// </summary>
    public int? PlantId { get; set; }

    [NotMapped]
    public string Name { get; set; } = string.Empty;
    [NotMapped]
    public string RoleName { get; set; } = string.Empty;
    [NotMapped]
    public int RoleId { get; set; }
}
