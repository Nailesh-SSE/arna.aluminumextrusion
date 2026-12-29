using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ITreatmentMasterService
{
    Task<List<TreatmentMasterDto>> GetAllAsync(int branchId = 0);
    Task<TreatmentMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateTreatmentMasterDto model);
    Task<bool> UpdateAsync(UpdateTreatmentMasterDto model);
    Task<bool> DeleteAsync(int id);
}
