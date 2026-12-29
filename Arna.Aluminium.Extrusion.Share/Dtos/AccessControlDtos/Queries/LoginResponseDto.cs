using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public bool IsLoginAllowed { get; set; } = true;
    public bool IsDisplayMachine { get; set; }

    /// <summary>
    /// Indicates whether the authenticated user has global administrative access across all branches.
    /// </summary>
    public bool IsGlobal { get; set; } = false;

    /// <summary>Assigned Company ID when the user belongs to a Company scope.</summary>
    public int? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public List<int> AllowedBranchIds { get; set; } = new();

    /// <summary>
    /// Active branches available for global admins or Company users to switch across.
    /// </summary>
    public List<BranchDto> AvailableBranches { get; set; } = new();

    // Plant-related access properties
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;
    public int? PlantId { get; set; }
    public string? PlantCode { get; set; }
    public string? PlantName { get; set; }
    public string? PlantIds { get; set; }
    public List<int> AllowedPlantIds { get; set; } = new();
    public List<string> AllowedPlantNames { get; set; } = new();
    public List<PlantDto> UserPlants { get; set; } = new();
    public string PlantNamesDisplay { get; set; } = string.Empty;
    public bool CanManageMultiplePlants { get; set; } = false;
}
