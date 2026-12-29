using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class WarehouseLocationService : IWarehouseLocationService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/warehouselocation";

    public WarehouseLocationService(HttpService http) => _http = http;

    public async Task<List<WarehouseLocationDto>> GetAllAsync(int warehouseId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (warehouseId > 0) queryParams.Add($"warehouseId={warehouseId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<WarehouseLocationDto>>(url) ?? new List<WarehouseLocationDto>();
    }

    public async Task<List<WarehouseLocationDto>> GetByWarehouseAsync(int warehouseId) =>
        await _http.GetAsync<List<WarehouseLocationDto>>($"{BaseUrl}/by-warehouse/{warehouseId}") ?? new List<WarehouseLocationDto>();

    public async Task<WarehouseLocationDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<WarehouseLocationDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateWarehouseLocationDto model)
    {
        var res = await _http.PostAsync<CreateWarehouseLocationDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateWarehouseLocationDto model)
    {
        var res = await _http.PostAsync<UpdateWarehouseLocationDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
