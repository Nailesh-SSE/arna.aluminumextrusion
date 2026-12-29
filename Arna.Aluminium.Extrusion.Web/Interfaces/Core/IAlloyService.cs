using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IAlloyService
{
    Task<List<AlloyDto>> GetAllAsync(int branchId = 0);
    Task<AlloyDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateAlloyDto model);
    Task<bool> UpdateAsync(UpdateAlloyDto model);
    Task<bool> DeleteAsync(int id);
}
