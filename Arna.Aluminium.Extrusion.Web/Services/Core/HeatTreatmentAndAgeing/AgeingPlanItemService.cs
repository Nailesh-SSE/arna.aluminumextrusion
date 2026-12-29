using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.HeatTreatmentAndAgeing;

public class AgeingPlanItemService(HttpService http) : IAgeingPlanItemService
{
    private const string BaseUrl = "api/heat-treatment/ageing-plan-item";

    public async Task<List<AgeingPlanItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<AgeingPlanItemRecordDto>>(url) ?? new();
    }

    public async Task<Result<AgeingPlanItemRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<AgeingPlanItemRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<AgeingPlanItemRecordDto>.Failure("AgeingPlanItem record not found.");

    public Task<Result<int>> CreateAsync(AgeingPlanItemRecordDto dto) =>
        http.PostResultAsync<AgeingPlanItemRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, AgeingPlanItemRecordDto dto) =>
        http.PutResultAsync<AgeingPlanItemRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}