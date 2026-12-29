using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class MachineTypeService : IMachineTypeService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/machinetype";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<MachineTypeDto> Data)> _cache = new();

    public MachineTypeService(HttpService http) => _http = http;

    public async Task<List<MachineTypeDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"machinetypes_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<MachineTypeDto>>(url) ?? new List<MachineTypeDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<MachineTypeDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<MachineTypeDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateMachineTypeDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateMachineTypeDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateMachineTypeDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateMachineTypeDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
