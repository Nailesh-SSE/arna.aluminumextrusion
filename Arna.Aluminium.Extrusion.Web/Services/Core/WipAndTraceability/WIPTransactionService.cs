using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class WIPTransactionService(HttpService http) : IWIPTransactionService
{
    private const string BaseUrl = "api/wip-traceability/wiptransaction";

    public async Task<List<WIPTransactionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<WIPTransactionRecordDto>>(url) ?? new();
    }

    public async Task<Result<WIPTransactionRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<WIPTransactionRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<WIPTransactionRecordDto>.Failure("WIPTransaction record not found.");

    public Task<Result<int>> CreateAsync(WIPTransactionRecordDto dto) =>
        http.PostResultAsync<WIPTransactionRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, WIPTransactionRecordDto dto) =>
        http.PutResultAsync<WIPTransactionRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}