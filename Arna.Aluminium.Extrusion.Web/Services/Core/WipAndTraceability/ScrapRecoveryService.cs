using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class ScrapRecoveryService(HttpService http) : IScrapRecoveryService
{
    private const string BaseUrl = "api/wip-traceability/scrap-recovery";

    public async Task<List<ScrapRecoveryRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<ScrapRecoveryRecordDto>>(url) ?? new();
    }

    public async Task<Result<ScrapRecoveryRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<ScrapRecoveryRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<ScrapRecoveryRecordDto>.Failure("ScrapRecovery record not found.");

    public Task<Result<int>> CreateAsync(ScrapRecoveryRecordDto dto) =>
        http.PostResultAsync<ScrapRecoveryRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, ScrapRecoveryRecordDto dto) =>
        http.PutResultAsync<ScrapRecoveryRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}