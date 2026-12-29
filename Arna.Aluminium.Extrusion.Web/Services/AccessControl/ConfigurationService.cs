using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class ConfigurationService : IConfigurationService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/configuration";

    public ConfigurationService(HttpService http) => _http = http;

    public async Task<List<ConfigurationDto>> GetConfigurationsAsync(int? branchId = null)
    {
        var url = branchId.HasValue ? $"{BaseUrl}?branchId={branchId.Value}" : BaseUrl;
        return await _http.GetAsync<List<ConfigurationDto>>(url) ?? new List<ConfigurationDto>();
    }

    public async Task<ConfigurationDto?> GetConfigurationByIdAsync(int id) =>
        await _http.GetAsync<ConfigurationDto>($"{BaseUrl}/{id}");

    public async Task<List<ConfigurationDto>> GetByKeyNameAsync(string configKey, string configName, int? branchId = null)
    {
        var url = $"{BaseUrl}/by-key-name?configKey={Uri.EscapeDataString(configKey)}&configName={Uri.EscapeDataString(configName)}";
        if (branchId.HasValue) url += $"&branchId={branchId.Value}";
        return await _http.GetAsync<List<ConfigurationDto>>(url) ?? new List<ConfigurationDto>();
    }

    public async Task<bool> CheckDuplicateAsync(int id, int? branchId, string configKey, string configValue)
    {
        var url = $"{BaseUrl}/check-duplicate?id={id}&configKey={Uri.EscapeDataString(configKey)}&configValue={Uri.EscapeDataString(configValue)}";
        if (branchId.HasValue) url += $"&branchId={branchId.Value}";
        return await _http.GetAsync<bool>(url);
    }

    public async Task<string[]> SearchKeysAsync(string search) =>
        await _http.GetAsync<string[]>($"{BaseUrl}/search-keys?search={Uri.EscapeDataString(search)}") ?? Array.Empty<string>();

    public async Task<string[]> SearchNamesAsync(string search) =>
        await _http.GetAsync<string[]>($"{BaseUrl}/search-names?search={Uri.EscapeDataString(search)}") ?? Array.Empty<string>();

    public async Task<int> CreateAsync(CreateConfigurationDto model)
    {
        var res = await _http.PostAsync<CreateConfigurationDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateConfigurationDto model)
    {
        var res = await _http.PostAsync<UpdateConfigurationDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
