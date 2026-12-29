using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class StockBalanceService : IStockBalanceService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/stockbalance";

    public StockBalanceService(HttpService http) => _http = http;

    public async Task<List<StockBalanceDto>> GetAllAsync(int branchId = 0, int plantId = 0, int warehouseId = 0, int itemId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");
        if (warehouseId > 0) queryParams.Add($"warehouseId={warehouseId}");
        if (itemId > 0) queryParams.Add($"itemId={itemId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<StockBalanceDto>>(url) ?? new List<StockBalanceDto>();
    }

    public async Task<bool> AdjustAsync(StockAdjustmentDto model)
    {
        var res = await _http.PostAsync<StockAdjustmentDto, Result>($"{BaseUrl}/adjust", model);
        return res?.IsSuccess ?? false;
    }
}

