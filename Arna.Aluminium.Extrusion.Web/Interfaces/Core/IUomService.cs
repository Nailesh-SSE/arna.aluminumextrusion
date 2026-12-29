using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IUomService
{
    Task<List<UomDto>> GetAllAsync(int branchId = 0);
    Task<UomDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateUomDto model);
    Task<bool> UpdateAsync(UpdateUomDto model);
    Task<bool> DeleteAsync(int id);
    Task<bool> SeedDefaultsAsync(int branchId = 0);
}
