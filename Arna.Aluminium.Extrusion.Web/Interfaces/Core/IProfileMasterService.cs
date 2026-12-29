using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IProfileMasterService
{
    Task<List<ProfileMasterDto>> GetAllAsync(int branchId = 0);
    Task<ProfileMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProfileMasterDto model);
    Task<bool> UpdateAsync(UpdateProfileMasterDto model);
    Task<bool> DeleteAsync(int id);
}
