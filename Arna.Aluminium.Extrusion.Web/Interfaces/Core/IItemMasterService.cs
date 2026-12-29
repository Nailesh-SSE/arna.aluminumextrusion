using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IItemMasterService
{
    Task<List<ItemMasterDto>> GetAllAsync(int branchId = 0, string? itemType = null);
    Task<ItemMasterDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateItemMasterDto model);
    Task<bool> UpdateAsync(UpdateItemMasterDto model);
    Task<bool> DeleteAsync(int id);
}
