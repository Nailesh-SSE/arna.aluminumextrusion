using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IWarehouseLocationService
{
    Task<List<WarehouseLocationDto>> GetAllAsync(int warehouseId = 0, int plantId = 0);
    Task<List<WarehouseLocationDto>> GetByWarehouseAsync(int warehouseId);
    Task<WarehouseLocationDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateWarehouseLocationDto model);
    Task<bool> UpdateAsync(UpdateWarehouseLocationDto model);
    Task<bool> DeleteAsync(int id);
}
