using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IPlantService
{
    Task<List<PlantDto>> GetAllPlantsAsync(int branchId = 0);
    Task<List<PlantDto>> GetPlantsByBranchAsync(int branchId);
    Task<PlantDto?> GetPlantByIdAsync(int id);
    Task<int> CreateAsync(CreatePlantDto model);
    Task<bool> UpdateAsync(UpdatePlantDto model);
    Task<bool> DeleteAsync(int id);
}
