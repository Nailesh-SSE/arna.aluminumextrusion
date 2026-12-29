using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ProductionOrderService : IProductionOrderService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/productionorder";

    public ProductionOrderService(HttpService http) => _http = http;

    public async Task<List<ProductionOrderDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<ProductionOrderDto>>(url) ?? new List<ProductionOrderDto>();
    }

    public async Task<PagedResult<ProductionOrderDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0)
    {
        var q = new List<string> { $"pageNumber={paging.NormalizedPageNumber}", $"pageSize={paging.NormalizedPageSize}" };
        if (branchId > 0) q.Add($"branchId={branchId}");
        if (plantId > 0) q.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(paging.SearchTerm)) q.Add($"searchTerm={System.Uri.EscapeDataString(paging.SearchTerm)}");
        if (!string.IsNullOrWhiteSpace(paging.SortBy)) q.Add($"sortBy={System.Uri.EscapeDataString(paging.SortBy)}");
        if (paging.SortDescending) q.Add("sortDescending=true");
        return await _http.GetAsync<PagedResult<ProductionOrderDto>>($"{BaseUrl}/paged?{string.Join("&", q)}") ?? new PagedResult<ProductionOrderDto>();
    }

    public async Task<List<SalesOrderReadyForPlanningDto>> GetReadyForPlanningAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}/ready-for-planning?{string.Join("&", queryParams)}" : $"{BaseUrl}/ready-for-planning";
        return await _http.GetAsync<List<SalesOrderReadyForPlanningDto>>(url) ?? new List<SalesOrderReadyForPlanningDto>();
    }

    public async Task<ProductionOrderDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ProductionOrderDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateProductionOrderDto model)
    {
        var res = await _http.PostAsync<CreateProductionOrderDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateProductionOrderDto model)
    {
        var res = await _http.PostAsync<UpdateProductionOrderDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> ReleaseAsync(int id, int userId = 1)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/release/{id}?userId={userId}", new { });
        return res?.IsSuccess ?? false;
    }

    public async Task<Result> ReleaseWithResultAsync(int id, int userId = 1)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/release/{id}?userId={userId}", new { });
        return res ?? Result.Failure("Failed to communicate with API server.");
    }

    public async Task<ProductionOrderStockAvailabilityDto?> CheckStockAvailabilityAsync(int id)
    {
        var res = await _http.GetAsync<Result<ProductionOrderStockAvailabilityDto>>($"{BaseUrl}/check-availability/{id}");
        return res?.Data;
    }

    public async Task<Result> CancelAsync(int id, int userId = 1)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/cancel/{id}?userId={userId}", new { });
        return res ?? Result.Failure("Failed to cancel production order.");
    }
}

