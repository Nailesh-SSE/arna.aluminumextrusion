using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IPermissionService
{
    Task<List<FormRulesPermissionDto>> GetRolePermissionsAsync(int roleId);
    Task<Dictionary<string, List<string>>> GetGroupedRolePermissionsAsync(int roleId);
    Task<bool> SavePermissionsAsync(SaveFormPermissionDto dto);
    Task<RoleRightsResponseDto?> CheckRoleRightsAsync(string formName, int roleId);
}
