using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IProcessRouteStepService
{
    Task<List<ProcessRouteStepDto>> GetAllAsync(int routeMasterId = 0);
    Task<List<ProcessRouteStepDto>> GetByRouteAsync(int routeMasterId);
    Task<ProcessRouteStepDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProcessRouteStepDto model);
    Task<bool> UpdateAsync(UpdateProcessRouteStepDto model);
    Task<bool> DeleteAsync(int id);
}
