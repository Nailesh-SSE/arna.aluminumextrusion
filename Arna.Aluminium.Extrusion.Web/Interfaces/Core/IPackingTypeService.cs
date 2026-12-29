using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IPackingTypeService
{
    Task<List<PackingTypeDto>> GetAllAsync(int branchId = 0);
    Task<PackingTypeDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreatePackingTypeDto model);
    Task<bool> UpdateAsync(UpdatePackingTypeDto model);
    Task<bool> DeleteAsync(int id);
}
