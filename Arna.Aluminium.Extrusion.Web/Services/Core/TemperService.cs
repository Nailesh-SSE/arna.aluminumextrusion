using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class TemperService : ITemperService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/temper";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<TemperDto> Data)> _cache = new();

    public TemperService(HttpService http) => _http = http;

    public async Task<List<TemperDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"temper_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<TemperDto>>(url) ?? new List<TemperDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<TemperDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<TemperDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateTemperDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateTemperDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateTemperDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateTemperDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
