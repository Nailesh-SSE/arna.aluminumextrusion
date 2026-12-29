using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class QualityPlanCheckpointService(HttpService http) : IQualityPlanCheckpointService
{
    private const string BaseUrl = "api/quality-management/quality-plan-checkpoint";

    public async Task<List<QualityPlanCheckpointRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<QualityPlanCheckpointRecordDto>>(url) ?? new();
    }

    public async Task<Result<QualityPlanCheckpointRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<QualityPlanCheckpointRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<QualityPlanCheckpointRecordDto>.Failure("QualityPlanCheckpoint record not found.");

    public Task<Result<int>> CreateAsync(QualityPlanCheckpointRecordDto dto) =>
        http.PostResultAsync<QualityPlanCheckpointRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, QualityPlanCheckpointRecordDto dto) =>
        http.PutResultAsync<QualityPlanCheckpointRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}