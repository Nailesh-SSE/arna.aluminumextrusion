using System.Collections.Concurrent;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class CategoryService : ICategoryService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/category";
    private static readonly ConcurrentDictionary<string, (DateTime Expiry, List<CategoryDto> Data)> _cache = new();

    public CategoryService(HttpService http) => _http = http;

    public async Task<List<CategoryDto>> GetAllAsync(int branchId = 0)
    {
        var key = $"categories_{branchId}";
        if (_cache.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<CategoryDto>>(url) ?? new List<CategoryDto>();
        _cache[key] = (DateTime.UtcNow.AddMinutes(5), data);
        return data;
    }

    public async Task<CategoryDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<CategoryDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateCategoryDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<CreateCategoryDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateCategoryDto model)
    {
        _cache.Clear();
        var res = await _http.PostAsync<UpdateCategoryDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _cache.Clear();
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
