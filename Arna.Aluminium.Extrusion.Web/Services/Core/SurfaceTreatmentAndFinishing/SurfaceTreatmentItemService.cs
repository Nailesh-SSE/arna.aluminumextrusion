using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.SurfaceTreatmentAndFinishing;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.SurfaceTreatmentAndFinishing;

public class SurfaceTreatmentItemService(HttpService http) : ISurfaceTreatmentItemService
{
    private const string BaseUrl = "api/surface-treatment/surface-treatment-item";

    public async Task<List<SurfaceTreatmentItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<SurfaceTreatmentItemRecordDto>>(url) ?? new();
    }

    public async Task<Result<SurfaceTreatmentItemRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<SurfaceTreatmentItemRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<SurfaceTreatmentItemRecordDto>.Failure("SurfaceTreatmentItem record not found.");

    public Task<Result<int>> CreateAsync(SurfaceTreatmentItemRecordDto dto) =>
        http.PostResultAsync<SurfaceTreatmentItemRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, SurfaceTreatmentItemRecordDto dto) =>
        http.PutResultAsync<SurfaceTreatmentItemRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}