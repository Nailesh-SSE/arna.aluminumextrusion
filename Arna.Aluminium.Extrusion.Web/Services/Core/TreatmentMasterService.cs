using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class TreatmentMasterService : ITreatmentMasterService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/treatmentmaster";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<TreatmentMasterDto> Data)> _cache = new();

    public TreatmentMasterService(HttpService http) => _http = http;

    public async Task<List<TreatmentMasterDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"treatment_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<TreatmentMasterDto>>(url) ?? new List<TreatmentMasterDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<TreatmentMasterDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<TreatmentMasterDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateTreatmentMasterDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateTreatmentMasterDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateTreatmentMasterDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateTreatmentMasterDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
