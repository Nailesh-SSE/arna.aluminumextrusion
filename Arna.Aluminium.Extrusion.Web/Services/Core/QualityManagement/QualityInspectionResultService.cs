using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class QualityInspectionResultService(HttpService http) : IQualityInspectionResultService
{
    private const string BaseUrl = "api/quality-management/quality-inspection-result";

    public async Task<List<QualityInspectionResultRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<QualityInspectionResultRecordDto>>(url) ?? new();
    }

    public async Task<Result<QualityInspectionResultRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<QualityInspectionResultRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<QualityInspectionResultRecordDto>.Failure("QualityInspectionResult record not found.");

    public Task<Result<int>> CreateAsync(QualityInspectionResultRecordDto dto) =>
        http.PostResultAsync<QualityInspectionResultRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, QualityInspectionResultRecordDto dto) =>
        http.PutResultAsync<QualityInspectionResultRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}