using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class BranchService : IBranchService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/branch";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<BranchDto> Data)> _cache = new();

    public BranchService(HttpService http) => _http = http;

    public async Task<List<BranchDto>> GetBranchesAsync()
    {
        const string key = "all_branches";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var data = await _http.GetAsync<List<BranchDto>>(BaseUrl) ?? new List<BranchDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public Task<List<BranchDto>> GetAllBranchesAsync() => GetBranchesAsync();

    public async Task<BranchDto?> GetBranchByIdAsync(int id) =>
        await _http.GetAsync<BranchDto>($"{BaseUrl}/{id}");

    public async Task<List<BranchDto>> GetBranchByUserIdAsync(int userId) =>
        await _http.GetAsync<List<BranchDto>>($"{BaseUrl}/user/{userId}") ?? new List<BranchDto>();

    public async Task<int> CreateAsync(CreateBranchDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateBranchDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateBranchDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateBranchDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
