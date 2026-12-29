using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ISalesOrderService
{
    Task<List<SalesOrderDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<SalesOrderDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<SalesOrderDto?> GetByIdAsync(int id);
    Task<List<SalesOrderPendingReviewItemDto>> GetPendingTechnicalReviewAsync(int branchId = 0, int plantId = 0);
    Task<int> CreateAsync(CreateSalesOrderDto model);
    Task<bool> UpdateAsync(UpdateSalesOrderDto model);
    Task<Result> DeleteAsync(int id);
}
