using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.SurfaceTreatmentAndFinishing;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.SurfaceTreatmentAndFinishing;

public class SurfaceTreatmentProcessLogService(HttpService http) : ISurfaceTreatmentProcessLogService
{
    private const string BaseUrl = "api/surface-treatment/surface-treatment-process-log";

    public async Task<List<SurfaceTreatmentProcessLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<SurfaceTreatmentProcessLogRecordDto>>(url) ?? new();
    }

    public async Task<Result<SurfaceTreatmentProcessLogRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<SurfaceTreatmentProcessLogRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<SurfaceTreatmentProcessLogRecordDto>.Failure("SurfaceTreatmentProcessLog record not found.");

    public Task<Result<int>> CreateAsync(SurfaceTreatmentProcessLogRecordDto dto) =>
        http.PostResultAsync<SurfaceTreatmentProcessLogRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, SurfaceTreatmentProcessLogRecordDto dto) =>
        http.PutResultAsync<SurfaceTreatmentProcessLogRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}