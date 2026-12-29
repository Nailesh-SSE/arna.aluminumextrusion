using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class StatusMasterService : IStatusMasterService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/statusmaster";
    private readonly ConcurrentDictionary<string, (DateTime Expiry, List<StatusMasterDto> Data)> _cache = new();

    public StatusMasterService(HttpService http) => _http = http;

    public async Task<List<StatusMasterDto>> GetAllAsync(int branchId = 0, string? group = null)
    {
        var key = $"all_{branchId}_{group ?? string.Empty}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (!string.IsNullOrWhiteSpace(group)) queryParams.Add($"group={Uri.EscapeDataString(group)}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        var data = await _http.GetAsync<List<StatusMasterDto>>(url) ?? new List<StatusMasterDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<List<StatusMasterDto>> GetByGroupAsync(string group, int branchId = 0)
    {
        var key = $"grp_{branchId}_{group}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}/by-group/{Uri.EscapeDataString(group)}?branchId={branchId}" : $"{BaseUrl}/by-group/{Uri.EscapeDataString(group)}";
        var data = await _http.GetAsync<List<StatusMasterDto>>(url) ?? new List<StatusMasterDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<StatusMasterDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<StatusMasterDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateStatusMasterDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateStatusMasterDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateStatusMasterDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateStatusMasterDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
