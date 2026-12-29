using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class UomService : IUomService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/uom";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<UomDto> Data)> _cache = new();

    public UomService(HttpService http) => _http = http;

    public async Task<List<UomDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"uom_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<UomDto>>(url) ?? new List<UomDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<UomDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<UomDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateUomDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateUomDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateUomDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateUomDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> SeedDefaultsAsync(int branchId = 0)
    {
        _cache.Clear();
        var url = branchId > 0 ? $"{BaseUrl}/seed-defaults?branchId={branchId}" : $"{BaseUrl}/seed-defaults";
        var res = await _http.PostAsync<object, Result>(url, new { });
        return res?.IsSuccess ?? false;
    }
}
