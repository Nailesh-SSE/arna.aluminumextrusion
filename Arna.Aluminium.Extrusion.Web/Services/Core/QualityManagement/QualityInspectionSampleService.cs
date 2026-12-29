using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class QualityInspectionSampleService(HttpService http) : IQualityInspectionSampleService
{
    private const string BaseUrl = "api/quality-management/quality-inspection-sample";

    public async Task<List<QualityInspectionSampleRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<QualityInspectionSampleRecordDto>>(url) ?? new();
    }

    public async Task<Result<QualityInspectionSampleRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<QualityInspectionSampleRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<QualityInspectionSampleRecordDto>.Failure("QualityInspectionSample record not found.");

    public Task<Result<int>> CreateAsync(QualityInspectionSampleRecordDto dto) =>
        http.PostResultAsync<QualityInspectionSampleRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, QualityInspectionSampleRecordDto dto) =>
        http.PutResultAsync<QualityInspectionSampleRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}