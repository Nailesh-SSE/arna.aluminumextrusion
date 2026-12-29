using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IProcessMasterService
{
    Task<List<ProcessMasterDto>> GetAllAsync(int branchId = 0, string? category = null);
    Task<ProcessMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProcessMasterDto model);
    Task<bool> UpdateAsync(UpdateProcessMasterDto model);
    Task<bool> DeleteAsync(int id);
}
