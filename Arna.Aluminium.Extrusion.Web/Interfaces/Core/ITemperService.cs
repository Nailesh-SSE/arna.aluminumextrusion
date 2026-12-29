using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ITemperService
{
    Task<List<TemperDto>> GetAllAsync(int branchId = 0);
    Task<TemperDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateTemperDto model);
    Task<bool> UpdateAsync(UpdateTemperDto model);
    Task<bool> DeleteAsync(int id);
}
