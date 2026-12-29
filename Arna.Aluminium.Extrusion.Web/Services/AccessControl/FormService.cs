using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class FormService : IFormService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/forms";

    public FormService(HttpService http) => _http = http;

    public async Task<List<FormDto>> GetFormsAsync() =>
        await _http.GetAsync<List<FormDto>>(BaseUrl) ?? new List<FormDto>();

    public async Task<List<FormDto>> GetMenuFormsByRoleAsync(int roleId, int branchId = 0) =>
        await _http.GetAsync<List<FormDto>>($"{BaseUrl}/by-role?roleId={roleId}&branchId={branchId}") ?? new List<FormDto>();

    public async Task<FormDto?> GetFormByIdAsync(int id) =>
        await _http.GetAsync<FormDto>($"{BaseUrl}/{id}");

    public async Task<List<FormDto>> GetByParentIdAsync(int parentId) =>
        await _http.GetAsync<List<FormDto>>($"{BaseUrl}/parent/{parentId}") ?? new List<FormDto>();

    public async Task<FormDto?> CheckFormCodeAsync(string formCode) =>
        await _http.GetAsync<FormDto>($"{BaseUrl}/check-code/{Uri.EscapeDataString(formCode)}");

    public async Task<int> CreateAsync(CreateFormsDto model)
    {
        var res = await _http.PostAsync<CreateFormsDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateFormsDto model)
    {
        var res = await _http.PostAsync<UpdateFormsDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
