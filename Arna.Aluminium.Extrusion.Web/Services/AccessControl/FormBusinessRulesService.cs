using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class FormBusinessRulesService : IFormBusinessRulesService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/form-business-rules";

    public FormBusinessRulesService(HttpService http) => _http = http;

    public async Task<List<FormBusinessRulesDto>> GetAllAsync(int formId = 0)
    {
        var url = formId > 0 ? $"{BaseUrl}?formId={formId}" : BaseUrl;
        return await _http.GetAsync<List<FormBusinessRulesDto>>(url) ?? new List<FormBusinessRulesDto>();
    }

    public async Task<FormBusinessRulesDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<FormBusinessRulesDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateFormBusinessRulesDto model)
    {
        var res = await _http.PostAsync<CreateFormBusinessRulesDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateFormBusinessRulesDto model)
    {
        var res = await _http.PostAsync<UpdateFormBusinessRulesDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
