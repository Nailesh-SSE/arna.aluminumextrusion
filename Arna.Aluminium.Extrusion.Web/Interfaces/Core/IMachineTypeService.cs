using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IMachineTypeService
{
    Task<List<MachineTypeDto>> GetAllAsync(int branchId = 0);
    Task<MachineTypeDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateMachineTypeDto model);
    Task<bool> UpdateAsync(UpdateMachineTypeDto model);
    Task<bool> DeleteAsync(int id);
}
