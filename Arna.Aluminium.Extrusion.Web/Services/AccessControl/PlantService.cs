using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class PlantService : IPlantService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/plant";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<PlantDto> Data)> _cache = new();

    public PlantService(HttpService http) => _http = http;

    public async Task<List<PlantDto>> GetAllPlantsAsync(int branchId = 0)
    {
        var key = $"plants_all_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<PlantDto>>(url) ?? new List<PlantDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<List<PlantDto>> GetPlantsByBranchAsync(int branchId)
    {
        var key = $"plants_by_comp_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var data = await _http.GetAsync<List<PlantDto>>($"{BaseUrl}/by-branch/{branchId}") ?? new List<PlantDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<PlantDto?> GetPlantByIdAsync(int id) =>
        await _http.GetAsync<PlantDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreatePlantDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreatePlantDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdatePlantDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdatePlantDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
