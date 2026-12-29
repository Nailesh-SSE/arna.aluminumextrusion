using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class AlloyService : IAlloyService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/alloy";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<AlloyDto> Data)> _cache = new();

    public AlloyService(HttpService http) => _http = http;

    public async Task<List<AlloyDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"alloy_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<AlloyDto>>(url) ?? new List<AlloyDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<AlloyDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<AlloyDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateAlloyDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateAlloyDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateAlloyDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateAlloyDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
