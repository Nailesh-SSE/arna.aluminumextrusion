using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.SurfaceTreatmentAndFinishing;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.SurfaceTreatmentAndFinishing;

public class SurfaceVendorMovementService(HttpService http) : ISurfaceVendorMovementService
{
    private const string BaseUrl = "api/surface-treatment/surface-vendor-movement";

    public async Task<List<SurfaceVendorMovementRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<SurfaceVendorMovementRecordDto>>(url) ?? new();
    }

    public async Task<Result<SurfaceVendorMovementRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<SurfaceVendorMovementRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<SurfaceVendorMovementRecordDto>.Failure("SurfaceVendorMovement record not found.");

    public Task<Result<int>> CreateAsync(SurfaceVendorMovementRecordDto dto) =>
        http.PostResultAsync<SurfaceVendorMovementRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, SurfaceVendorMovementRecordDto dto) =>
        http.PutResultAsync<SurfaceVendorMovementRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}