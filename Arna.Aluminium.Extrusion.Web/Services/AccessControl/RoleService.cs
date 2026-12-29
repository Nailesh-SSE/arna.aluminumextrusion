using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class RoleService : IRoleService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/roles";

    public RoleService(HttpService http) => _http = http;

    public async Task<List<RoleDto>> GetRolesAsync(int roleId = 0, int branchId = 0)
    {
        var query = new List<string>();
        if (roleId > 0) query.Add($"roleId={roleId}");
        if (branchId > 0) query.Add($"branchId={branchId}");
        var url = query.Any() ? $"{BaseUrl}?{string.Join("&", query)}" : BaseUrl;
        return await _http.GetAsync<List<RoleDto>>(url) ?? new List<RoleDto>();
    }

    public async Task<List<RoleDto>> GetRolesByLevelAsync(int sessionRoleId = 1) =>
        await _http.GetAsync<List<RoleDto>>($"{BaseUrl}/by-level?sessionRoleId={sessionRoleId}") ?? new List<RoleDto>();

    public async Task<RoleDto?> GetRoleByIdAsync(int id) =>
        await _http.GetAsync<RoleDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateRoleDto model)
    {
        var res = await _http.PostAsync<CreateRoleDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateRoleDto model)
    {
        var res = await _http.PostAsync<UpdateRoleDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
