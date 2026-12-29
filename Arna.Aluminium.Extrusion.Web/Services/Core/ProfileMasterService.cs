using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ProfileMasterService : IProfileMasterService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/profilemaster";

    public ProfileMasterService(HttpService http) => _http = http;

    public async Task<List<ProfileMasterDto>> GetAllAsync(int branchId = 0)
    {
        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        return await _http.GetAsync<List<ProfileMasterDto>>(url) ?? new List<ProfileMasterDto>();
    }

    public async Task<ProfileMasterDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ProfileMasterDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateProfileMasterDto model)
    {
        var res = await _http.PostAsync<CreateProfileMasterDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateProfileMasterDto model)
    {
        var res = await _http.PostAsync<UpdateProfileMasterDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
