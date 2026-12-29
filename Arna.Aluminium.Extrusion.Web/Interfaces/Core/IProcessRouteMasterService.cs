using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IProcessRouteMasterService
{
    Task<List<ProcessRouteMasterDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<List<ProcessRouteMasterDto>> GetByPlantAsync(int plantId);
    Task<ProcessRouteMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProcessRouteMasterDto model);
    Task<bool> UpdateAsync(UpdateProcessRouteMasterDto model);
    Task<bool> DeleteAsync(int id);
}
