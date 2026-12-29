namespace Arna.Aluminium.Extrusion.Application.Common.Interfaces;

/// <summary>
/// Provides the current authenticated user's identity and tenant scope.
/// </summary>
public interface ICurrentUserService
{
    int UserId { get; }
    int CompanyId { get; }
    int BranchId { get; }
    int PlantId { get; }
    int RoleId { get; }
    bool IsGlobal { get; }
    bool IsCompanyScoped { get; }
    IReadOnlyList<int> AllowedBranchIds { get; }
    IReadOnlyList<int> AllowedPlantIds { get; }
}
