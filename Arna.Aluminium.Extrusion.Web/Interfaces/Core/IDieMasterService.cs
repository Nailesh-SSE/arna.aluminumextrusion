using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IDieMasterService
{
    Task<List<DieMasterDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<DieMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateDieMasterDto model);
    Task<bool> UpdateAsync(UpdateDieMasterDto model);
    Task<bool> DeleteAsync(int id);
}
