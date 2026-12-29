using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ProcessMasterService : IProcessMasterService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/processmaster";

    public ProcessMasterService(HttpService http) => _http = http;

    public async Task<List<ProcessMasterDto>> GetAllAsync(int branchId = 0, string? category = null)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (!string.IsNullOrWhiteSpace(category)) queryParams.Add($"category={Uri.EscapeDataString(category)}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<ProcessMasterDto>>(url) ?? new List<ProcessMasterDto>();
    }

    public async Task<ProcessMasterDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ProcessMasterDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateProcessMasterDto model)
    {
        var res = await _http.PostAsync<CreateProcessMasterDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateProcessMasterDto model)
    {
        var res = await _http.PostAsync<UpdateProcessMasterDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
