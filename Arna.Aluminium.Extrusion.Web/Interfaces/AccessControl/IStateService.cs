using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IStateService
{
    Task<List<StateDto>> GetAllStatesAsync(int branchId = 0);
    Task<StateDto?> GetStateByIdAsync(int id);
    Task<int> CreateAsync(CreateStateDto model);
    Task<bool> UpdateAsync(UpdateStateDto model);
    Task<bool> DeleteAsync(int id);
}
