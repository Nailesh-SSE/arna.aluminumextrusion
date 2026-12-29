using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ProcessRouteStepService : IProcessRouteStepService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/processroutestep";

    public ProcessRouteStepService(HttpService http) => _http = http;

    public async Task<List<ProcessRouteStepDto>> GetAllAsync(int routeMasterId = 0)
    {
        var url = routeMasterId > 0 ? $"{BaseUrl}?routeMasterId={routeMasterId}" : BaseUrl;
        return await _http.GetAsync<List<ProcessRouteStepDto>>(url) ?? new List<ProcessRouteStepDto>();
    }

    public async Task<List<ProcessRouteStepDto>> GetByRouteAsync(int routeMasterId) =>
        await _http.GetAsync<List<ProcessRouteStepDto>>($"{BaseUrl}/by-route/{routeMasterId}") ?? new List<ProcessRouteStepDto>();

    public async Task<ProcessRouteStepDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ProcessRouteStepDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateProcessRouteStepDto model)
    {
        var res = await _http.PostAsync<CreateProcessRouteStepDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateProcessRouteStepDto model)
    {
        var res = await _http.PostAsync<UpdateProcessRouteStepDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
