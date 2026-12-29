using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ProcessRouteMasterService : IProcessRouteMasterService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/processroutemaster";

    public ProcessRouteMasterService(HttpService http) => _http = http;

    public async Task<List<ProcessRouteMasterDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<ProcessRouteMasterDto>>(url) ?? new List<ProcessRouteMasterDto>();
    }

    public async Task<List<ProcessRouteMasterDto>> GetByPlantAsync(int plantId) =>
        await _http.GetAsync<List<ProcessRouteMasterDto>>($"{BaseUrl}/by-plant/{plantId}") ?? new List<ProcessRouteMasterDto>();

    public async Task<ProcessRouteMasterDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ProcessRouteMasterDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateProcessRouteMasterDto model)
    {
        var res = await _http.PostAsync<CreateProcessRouteMasterDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateProcessRouteMasterDto model)
    {
        var res = await _http.PostAsync<UpdateProcessRouteMasterDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
