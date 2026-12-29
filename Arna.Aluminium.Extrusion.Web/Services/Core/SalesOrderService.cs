using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class SalesOrderService : ISalesOrderService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/salesorder";

    public SalesOrderService(HttpService http) => _http = http;

    public async Task<List<SalesOrderDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<SalesOrderDto>>(url) ?? new List<SalesOrderDto>();
    }

    public async Task<PagedResult<SalesOrderDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0)
    {
        var q = new List<string> { $"pageNumber={paging.NormalizedPageNumber}", $"pageSize={paging.NormalizedPageSize}" };
        if (branchId > 0) q.Add($"branchId={branchId}");
        if (plantId > 0) q.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(paging.SearchTerm)) q.Add($"searchTerm={System.Uri.EscapeDataString(paging.SearchTerm)}");
        if (!string.IsNullOrWhiteSpace(paging.SortBy)) q.Add($"sortBy={System.Uri.EscapeDataString(paging.SortBy)}");
        if (paging.SortDescending) q.Add("sortDescending=true");
        return await _http.GetAsync<PagedResult<SalesOrderDto>>($"{BaseUrl}/paged?{string.Join("&", q)}") ?? new PagedResult<SalesOrderDto>();
    }

    public async Task<SalesOrderDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<SalesOrderDto>($"{BaseUrl}/{id}");

    public async Task<List<SalesOrderPendingReviewItemDto>> GetPendingTechnicalReviewAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}/pending-technical-review?{string.Join("&", queryParams)}" : $"{BaseUrl}/pending-technical-review";
        return await _http.GetAsync<List<SalesOrderPendingReviewItemDto>>(url) ?? new List<SalesOrderPendingReviewItemDto>();
    }

    public async Task<int> CreateAsync(CreateSalesOrderDto model)
    {
        var res = await _http.PostAsync<CreateSalesOrderDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateSalesOrderDto model)
    {
        var res = await _http.PostAsync<UpdateSalesOrderDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res ?? Result.Failure("Failed to communicate with service.");
    }
}
