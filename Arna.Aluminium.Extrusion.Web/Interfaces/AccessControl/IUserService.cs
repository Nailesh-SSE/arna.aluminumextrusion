using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IUserService
{
    Task<List<UserDto>> GetUsersAsync(int branchId = 0);
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<int> CreateAsync(CreateUserDto model);
    Task<bool> UpdateAsync(UpdateUserDto model);
    Task<bool> DeleteAsync(int id);
    Task<bool> ChangePasswordAsync(ChangePasswordDto dto);
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
}
