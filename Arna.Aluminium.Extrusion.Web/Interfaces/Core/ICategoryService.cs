using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync(int branchId = 0);
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateCategoryDto model);
    Task<bool> UpdateAsync(UpdateCategoryDto model);
    Task<bool> DeleteAsync(int id);
}
