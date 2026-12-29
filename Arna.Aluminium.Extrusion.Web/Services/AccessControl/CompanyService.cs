using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class CompanyService : ICompanyService
{
    private readonly HttpService _http;

    public CompanyService(HttpService http) => _http = http;

    public async Task<List<CompanyDto>> GetAllAsync() =>
        await _http.GetAsync<List<CompanyDto>>("api/company") ?? new();

    public Task<CompanyDto?> GetByIdAsync(int id) =>
        _http.GetAsync<CompanyDto>($"api/company/{id}");

    public Task<Result<int>> CreateAsync(CreateCompanyDto dto) =>
        _http.PostResultAsync<CreateCompanyDto, int>("api/company/create", dto);

    public Task<Result> UpdateAsync(UpdateCompanyDto dto) =>
        _http.PostResultAsync("api/company/update", dto);

    public Task<Result> DeleteAsync(int id) =>
        _http.PostResultAsync($"api/company/delete/{id}", new { });
}
