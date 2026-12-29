using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IProductionOrderService
{
    Task<List<ProductionOrderDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<ProductionOrderDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<List<SalesOrderReadyForPlanningDto>> GetReadyForPlanningAsync(int branchId = 0, int plantId = 0);
    Task<ProductionOrderDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProductionOrderDto model);
    Task<bool> UpdateAsync(UpdateProductionOrderDto model);
    Task<bool> DeleteAsync(int id);
    Task<bool> ReleaseAsync(int id, int userId = 1);
    Task<Result> ReleaseWithResultAsync(int id, int userId = 1);
    Task<ProductionOrderStockAvailabilityDto?> CheckStockAvailabilityAsync(int id);
    Task<Result> CancelAsync(int id, int userId = 1);
}

