using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class SupplierService : ISupplierService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/supplier";

    private static readonly ConcurrentDictionary<string, (List<SupplierDto> Data, DateTime Expiry)> _cache = new();
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public SupplierService(HttpService http) => _http = http;

    public async Task<List<SupplierDto>> GetAllAsync(int branchId = 0)
    {
        var cacheKey = $"Supplier_All_{branchId}";
        if (_cache.TryGetValue(cacheKey, out var cached) && cached.Expiry > DateTime.UtcNow)
            return cached.Data;

        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        var data = await _http.GetAsync<List<SupplierDto>>(url) ?? new List<SupplierDto>();
        _cache[cacheKey] = (data, DateTime.UtcNow.Add(CacheDuration));
        return data;
    }

    public async Task<SupplierDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<SupplierDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateSupplierDto model)
    {
        var res = await _http.PostAsync<CreateSupplierDto, Result<int>>($"{BaseUrl}/create", model);
        InvalidateCache();
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateSupplierDto model)
    {
        var res = await _http.PostAsync<UpdateSupplierDto, Result>($"{BaseUrl}/update", model);
        InvalidateCache();
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        InvalidateCache();
        return res?.IsSuccess ?? false;
    }

    private static void InvalidateCache() => _cache.Clear();
}

