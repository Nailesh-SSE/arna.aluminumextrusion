using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class PermissionService : IPermissionService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/permissions";

    public PermissionService(HttpService http) => _http = http;

    public async Task<List<FormRulesPermissionDto>> GetRolePermissionsAsync(int roleId) =>
        await _http.GetAsync<List<FormRulesPermissionDto>>($"{BaseUrl}/by-role/{roleId}") ?? new List<FormRulesPermissionDto>();

    public async Task<Dictionary<string, List<string>>> GetGroupedRolePermissionsAsync(int roleId) =>
        await _http.GetAsync<Dictionary<string, List<string>>>($"{BaseUrl}/grouped/{roleId}") ?? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

    public async Task<RoleRightsResponseDto?> CheckRoleRightsAsync(string formName, int roleId) =>
        await _http.GetAsync<RoleRightsResponseDto>($"{BaseUrl}/check-rights?formName={Uri.EscapeDataString(formName)}&roleId={roleId}");

    public async Task<bool> SavePermissionsAsync(SaveFormPermissionDto dto)
    {
        var res = await _http.PostAsync<SaveFormPermissionDto, Result>($"{BaseUrl}/save", dto);
        return res?.IsSuccess ?? false;
    }
}
