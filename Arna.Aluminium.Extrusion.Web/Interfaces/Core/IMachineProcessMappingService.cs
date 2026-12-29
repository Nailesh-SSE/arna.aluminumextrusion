using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IMachineProcessMappingService
{
    Task<List<MachineProcessMappingDto>> GetAllAsync(int branchId = 0, int machineId = 0);
    Task<List<MachineProcessMappingDto>> GetByMachineAsync(int machineId);
    Task<MachineProcessMappingDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateMachineProcessMappingDto model);
    Task<bool> UpdateAsync(UpdateMachineProcessMappingDto model);
    Task<bool> DeleteAsync(int id);
}
