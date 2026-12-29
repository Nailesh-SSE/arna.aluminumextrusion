using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IUsersInRoleService
{
    Task<List<UsersInRoleDto>> GetAllAsync(int branchId = 0);
    Task<UsersInRoleDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateUsersInRoleDto model);
    Task<bool> UpdateAsync(UpdateUsersInRoleDto model);
    Task<bool> DeleteAsync(int id);
}
