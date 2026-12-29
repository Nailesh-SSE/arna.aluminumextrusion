using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class PackingTypeService : IPackingTypeService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/packingtype";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<PackingTypeDto> Data)> _cache = new();

    public PackingTypeService(HttpService http) => _http = http;

    public async Task<List<PackingTypeDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"packing_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<PackingTypeDto>>(url) ?? new List<PackingTypeDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<PackingTypeDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<PackingTypeDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreatePackingTypeDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreatePackingTypeDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdatePackingTypeDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdatePackingTypeDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
