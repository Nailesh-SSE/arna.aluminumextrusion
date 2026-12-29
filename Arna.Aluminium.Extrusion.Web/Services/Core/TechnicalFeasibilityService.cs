using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class TechnicalFeasibilityService : ITechnicalFeasibilityService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/technicalfeasibility";

    public TechnicalFeasibilityService(HttpService http) => _http = http;

    public async Task<List<TechnicalFeasibilityReviewDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<TechnicalFeasibilityReviewDto>>(url) ?? new List<TechnicalFeasibilityReviewDto>();
    }

    public async Task<TechnicalFeasibilityReviewDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<TechnicalFeasibilityReviewDto>($"{BaseUrl}/{id}");

    public async Task<TechnicalFeasibilityReviewDto?> GetByOrderItemIdAsync(int salesOrderItemId) =>
        await _http.GetAsync<TechnicalFeasibilityReviewDto>($"{BaseUrl}/order-item/{salesOrderItemId}");

    public async Task<int> CreateAsync(CreateTechnicalFeasibilityReviewDto model)
    {
        var res = await _http.PostAsync<CreateTechnicalFeasibilityReviewDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateTechnicalFeasibilityReviewDto model)
    {
        var res = await _http.PostAsync<UpdateTechnicalFeasibilityReviewDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
