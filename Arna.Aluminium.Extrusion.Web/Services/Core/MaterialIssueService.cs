using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class MaterialIssueService : IMaterialIssueService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/materialissue";

    public MaterialIssueService(HttpService http) => _http = http;

    public async Task<List<MaterialIssueDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<MaterialIssueDto>>(url) ?? new List<MaterialIssueDto>();
    }

    public async Task<PagedResult<MaterialIssueDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0)
    {
        var q = new List<string> { $"pageNumber={paging.NormalizedPageNumber}", $"pageSize={paging.NormalizedPageSize}" };
        if (branchId > 0) q.Add($"branchId={branchId}");
        if (plantId > 0) q.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(paging.SearchTerm)) q.Add($"searchTerm={System.Uri.EscapeDataString(paging.SearchTerm)}");
        if (!string.IsNullOrWhiteSpace(paging.SortBy)) q.Add($"sortBy={System.Uri.EscapeDataString(paging.SortBy)}");
        if (paging.SortDescending) q.Add("sortDescending=true");
        return await _http.GetAsync<PagedResult<MaterialIssueDto>>($"{BaseUrl}/paged?{string.Join("&", q)}") ?? new PagedResult<MaterialIssueDto>();
    }

    public async Task<MaterialIssueDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<MaterialIssueDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateMaterialIssueDto model)
    {
        var res = await _http.PostAsync<CreateMaterialIssueDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateMaterialIssueDto model)
    {
        var res = await _http.PostAsync<UpdateMaterialIssueDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> PostAsync(int id, int userId = 1)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/post/{id}?userId={userId}", new { });
        return res?.IsSuccess ?? false;
    }
}

