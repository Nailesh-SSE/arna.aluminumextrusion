using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IWarehouseService
{
    Task<List<WarehouseDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<List<WarehouseDto>> GetByPlantAsync(int plantId);
    Task<WarehouseDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateWarehouseDto model);
    Task<bool> UpdateAsync(UpdateWarehouseDto model);
    Task<bool> DeleteAsync(int id);
}
