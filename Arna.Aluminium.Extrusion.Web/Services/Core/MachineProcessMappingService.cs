using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class MachineProcessMappingService : IMachineProcessMappingService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/machineprocessmapping";

    public MachineProcessMappingService(HttpService http) => _http = http;

    public async Task<List<MachineProcessMappingDto>> GetAllAsync(int branchId = 0, int machineId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (machineId > 0) queryParams.Add($"machineId={machineId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<MachineProcessMappingDto>>(url) ?? new List<MachineProcessMappingDto>();
    }

    public async Task<List<MachineProcessMappingDto>> GetByMachineAsync(int machineId) =>
        await _http.GetAsync<List<MachineProcessMappingDto>>($"{BaseUrl}/by-machine/{machineId}") ?? new List<MachineProcessMappingDto>();

    public async Task<MachineProcessMappingDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<MachineProcessMappingDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateMachineProcessMappingDto model)
    {
        var res = await _http.PostAsync<CreateMachineProcessMappingDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateMachineProcessMappingDto model)
    {
        var res = await _http.PostAsync<UpdateMachineProcessMappingDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
