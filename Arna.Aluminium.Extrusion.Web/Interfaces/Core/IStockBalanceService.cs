using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IStockBalanceService
{
    Task<List<StockBalanceDto>> GetAllAsync(int branchId = 0, int plantId = 0, int warehouseId = 0, int itemId = 0);
    Task<bool> AdjustAsync(StockAdjustmentDto model);
}

