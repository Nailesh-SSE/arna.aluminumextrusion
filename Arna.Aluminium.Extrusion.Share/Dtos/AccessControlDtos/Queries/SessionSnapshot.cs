using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class SessionSnapshot
{
    public string AccessToken { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public int BranchId { get; set; }
    public string? BranchName { get; set; }
    public bool IsDisplayMachine { get; set; }
    public bool IsGlobal { get; set; } = false;
    public int? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public List<int>? AllowedBranchIds { get; set; }
    public List<BranchDto>? AvailableBranches { get; set; }
    public Dictionary<string, List<string>>? Permissions { get; set; }
    public List<UserMenuFormDto>? MenuForms { get; set; }

    // Plant-related session state
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;
    public int? PlantId { get; set; }
    public string? PlantCode { get; set; }
    public string? PlantName { get; set; }
    public string? PlantIds { get; set; }
    public List<int>? AllowedPlantIds { get; set; }
    public List<string>? AllowedPlantNames { get; set; }
    public List<PlantDto>? UserPlants { get; set; }
    public string? PlantNamesDisplay { get; set; }
    public bool CanManageMultiplePlants { get; set; }
}
