using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IRoleService
{
    Task<List<RoleDto>> GetRolesAsync(int roleId = 0, int branchId = 0);
    Task<List<RoleDto>> GetRolesByLevelAsync(int sessionRoleId = 1);
    Task<RoleDto?> GetRoleByIdAsync(int id);
    Task<int> CreateAsync(CreateRoleDto model);
    Task<bool> UpdateAsync(UpdateRoleDto model);
    Task<bool> DeleteAsync(int id);
}
