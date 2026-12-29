using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Name => $"{FirstName} {LastName}".Trim();
    public string UserName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public bool IsLoginAllowed { get; set; } = true;
    public int UserTypeId { get; set; }
    public string? UserType { get; set; }

    public bool IsGlobal { get; set; } = false;

    /// <summary>Assigned Company ID for Company-level users.</summary>
    public int? CompanyId { get; set; }
    public string? CompanyName { get; set; }

    /// <summary>Primary/default plant on the Users row.</summary>
    public int? PlantId { get; set; }
    public string? PlantName { get; set; }

    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string? BranchName { get; set; }

    /// <summary>Branch-wide or Plant-restricted access scope from UsersInRole.</summary>
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;

    /// <summary>JSON string of assigned plant IDs e.g. "[1,2]" from UsersInRole.</summary>
    public string? PlantIds { get; set; }

    /// <summary>Human-readable plant scope label for display in lists.</summary>
    public string PlantNamesDisplay { get; set; } = string.Empty;

    /// <summary>Parsed list of plant IDs for the edit form.</summary>
    public List<int> SelectedPlantIds { get; set; } = new();

    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
