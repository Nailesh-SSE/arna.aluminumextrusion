using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ItemMasterService : IItemMasterService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/itemmaster";

    public ItemMasterService(HttpService http) => _http = http;

    public async Task<List<ItemMasterDto>> GetAllAsync(int branchId = 0, string? itemType = null)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (!string.IsNullOrWhiteSpace(itemType)) queryParams.Add($"itemType={itemType}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<ItemMasterDto>>(url) ?? new List<ItemMasterDto>();
    }

    public async Task<ItemMasterDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ItemMasterDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateItemMasterDto model)
    {
        var res = await _http.PostAsync<CreateItemMasterDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateItemMasterDto model)
    {
        var res = await _http.PostAsync<UpdateItemMasterDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
