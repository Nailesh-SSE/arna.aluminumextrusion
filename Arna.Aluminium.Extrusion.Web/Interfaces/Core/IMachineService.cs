using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IMachineService
{
    Task<List<MachineDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<List<MachineDto>> GetByPlantAsync(int plantId);
    Task<MachineDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateMachineDto model);
    Task<bool> UpdateAsync(UpdateMachineDto model);
    Task<bool> DeleteAsync(int id);
}
