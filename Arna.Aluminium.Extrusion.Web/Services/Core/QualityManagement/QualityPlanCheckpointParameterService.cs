using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class QualityPlanCheckpointParameterService(HttpService http) : IQualityPlanCheckpointParameterService
{
    private const string BaseUrl = "api/quality-management/quality-plan-checkpoint-parameter";

    public async Task<List<QualityPlanCheckpointParameterRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<QualityPlanCheckpointParameterRecordDto>>(url) ?? new();
    }

    public async Task<Result<QualityPlanCheckpointParameterRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<QualityPlanCheckpointParameterRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<QualityPlanCheckpointParameterRecordDto>.Failure("QualityPlanCheckpointParameter record not found.");

    public Task<Result<int>> CreateAsync(QualityPlanCheckpointParameterRecordDto dto) =>
        http.PostResultAsync<QualityPlanCheckpointParameterRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, QualityPlanCheckpointParameterRecordDto dto) =>
        http.PutResultAsync<QualityPlanCheckpointParameterRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}