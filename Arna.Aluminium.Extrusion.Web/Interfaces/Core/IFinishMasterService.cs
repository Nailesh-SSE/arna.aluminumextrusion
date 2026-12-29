using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IFinishMasterService
{
    Task<List<FinishMasterDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<FinishMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateFinishMasterDto model);
    Task<bool> UpdateAsync(UpdateFinishMasterDto model);
    Task<bool> DeleteAsync(int id);
}
