using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateUserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string ContactNo { get; set; } = string.Empty;
    public bool IsLoginAllowed { get; set; } = true;
    public string? UserType { get; set; }
    public bool IsGlobal { get; set; } = false;

    /// <summary>Primary/default plant on the Users row.</summary>
    public int? PlantId { get; set; }

    public int RoleId { get; set; }
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }

    /// <summary>Branch-wide or Plant-restricted scope.</summary>
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;

    /// <summary>Explicit plant IDs for multi-plant scoped users.</summary>
    public List<int> PlantIds { get; set; } = new();

    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
