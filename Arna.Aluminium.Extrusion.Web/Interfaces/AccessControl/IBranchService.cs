using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IBranchService
{
    Task<List<BranchDto>> GetBranchesAsync();
    Task<List<BranchDto>> GetAllBranchesAsync();
    Task<BranchDto?> GetBranchByIdAsync(int id);
    Task<List<BranchDto>> GetBranchByUserIdAsync(int userId);
    Task<int> CreateAsync(CreateBranchDto model);
    Task<bool> UpdateAsync(UpdateBranchDto model);
    Task<bool> DeleteAsync(int id);
}
