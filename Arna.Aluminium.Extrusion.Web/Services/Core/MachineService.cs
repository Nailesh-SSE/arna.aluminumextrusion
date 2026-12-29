using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class MachineService : IMachineService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/machine";

    public MachineService(HttpService http) => _http = http;

    public async Task<List<MachineDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<MachineDto>>(url) ?? new List<MachineDto>();
    }

    public async Task<List<MachineDto>> GetByPlantAsync(int plantId) =>
        await _http.GetAsync<List<MachineDto>>($"{BaseUrl}/by-plant/{plantId}") ?? new List<MachineDto>();

    public async Task<MachineDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<MachineDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateMachineDto model)
    {
        var res = await _http.PostAsync<CreateMachineDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateMachineDto model)
    {
        var res = await _http.PostAsync<UpdateMachineDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
