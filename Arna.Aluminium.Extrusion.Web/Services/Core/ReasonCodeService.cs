using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class ReasonCodeService : IReasonCodeService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/reasoncode";

    public ReasonCodeService(HttpService http) => _http = http;

    public async Task<List<ReasonCodeDto>> GetAllAsync(int branchId = 0, int plantId = 0, string? reasonType = null)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(reasonType)) queryParams.Add($"reasonType={Uri.EscapeDataString(reasonType)}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<ReasonCodeDto>>(url) ?? new List<ReasonCodeDto>();
    }

    public async Task<ReasonCodeDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<ReasonCodeDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateReasonCodeDto model)
    {
        var res = await _http.PostAsync<CreateReasonCodeDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateReasonCodeDto model)
    {
        var res = await _http.PostAsync<UpdateReasonCodeDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
