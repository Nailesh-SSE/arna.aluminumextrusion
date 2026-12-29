using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class CreateUserDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public bool IsLoginAllowed { get; set; } = true;
    public string? UserType { get; set; }
    public bool IsGlobal { get; set; } = false;
    public int RoleId { get; set; }
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }

    /// <summary>
    /// Defines whether the user is scoped to the whole branch or specific plant(s).
    /// </summary>
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;

    /// <summary>
    /// Explicit list of plant IDs for Plant-scoped users (multi-plant support).
    /// Replaces the old single PlantId for UsersInRole. Single PlantId is still
    /// set on the Users row as the primary/default plant.
    /// </summary>
    public List<int> PlantIds { get; set; } = new();

    /// <summary>Primary/default plant written to the Users row.</summary>
    public int? PlantId { get; set; }

    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}
