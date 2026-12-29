using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class QualityMeasurementService(HttpService http) : IQualityMeasurementService
{
    private const string BaseUrl = "api/quality-management/quality-measurement";

    public async Task<List<QualityMeasurementRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<QualityMeasurementRecordDto>>(url) ?? new();
    }

    public async Task<Result<QualityMeasurementRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<QualityMeasurementRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<QualityMeasurementRecordDto>.Failure("QualityMeasurement record not found.");

    public Task<Result<int>> CreateAsync(QualityMeasurementRecordDto dto) =>
        http.PostResultAsync<QualityMeasurementRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, QualityMeasurementRecordDto dto) =>
        http.PutResultAsync<QualityMeasurementRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}