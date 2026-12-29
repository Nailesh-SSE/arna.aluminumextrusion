using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IStatusMasterService
{
    Task<List<StatusMasterDto>> GetAllAsync(int branchId = 0, string? group = null);
    Task<List<StatusMasterDto>> GetByGroupAsync(string group, int branchId = 0);
    Task<StatusMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateStatusMasterDto model);
    Task<bool> UpdateAsync(UpdateStatusMasterDto model);
    Task<bool> DeleteAsync(int id);
}
