using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class StateService : IStateService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/state";

    public StateService(HttpService http) => _http = http;

    public async Task<List<StateDto>> GetAllStatesAsync(int branchId = 0)
    {
        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        return await _http.GetAsync<List<StateDto>>(url) ?? new List<StateDto>();
    }

    public async Task<StateDto?> GetStateByIdAsync(int id) =>
        await _http.GetAsync<StateDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateStateDto model)
    {
        var res = await _http.PostAsync<CreateStateDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateStateDto model)
    {
        var res = await _http.PostAsync<UpdateStateDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
