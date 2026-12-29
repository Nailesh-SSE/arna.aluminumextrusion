using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class WIPBatchService(HttpService http) : IWIPBatchService
{
    private const string BaseUrl = "api/wip-traceability/wipbatch";

    public async Task<List<WIPBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0, int beforeId = int.MaxValue, int pageSize = 50)
    {
        var qs = new List<string> { $"beforeId={beforeId}", $"pageSize={pageSize}" };
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<WIPBatchRecordDto>>(url) ?? new();
    }

    public async Task<Result<WIPBatchRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<WIPBatchRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<WIPBatchRecordDto>.Failure("WIPBatch record not found.");

    public Task<Result<int>> CreateAsync(WIPBatchRecordDto dto) =>
        http.PostResultAsync<WIPBatchRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, WIPBatchRecordDto dto) =>
        http.PutResultAsync<WIPBatchRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}
