using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Arna.Aluminium.Extrusion.Domain.Enums;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class UsersInRole : BaseEntity
{
    public int RoleId { get; set; }
    public int UserId { get; set; }
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;
    public string? PlantIds { get; set; } // Stores JSON array of assigned plant IDs, e.g. "[1, 2]"
}
