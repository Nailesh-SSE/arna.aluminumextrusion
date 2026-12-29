using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class WIPTransferService(HttpService http) : IWIPTransferService
{
    private const string BaseUrl = "api/wip-traceability/wiptransfer";

    public async Task<List<WIPTransferRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<WIPTransferRecordDto>>(url) ?? new();
    }

    public async Task<Result<WIPTransferRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<WIPTransferRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<WIPTransferRecordDto>.Failure("WIPTransfer record not found.");

    public Task<Result<int>> CreateAsync(WIPTransferRecordDto dto) =>
        http.PostResultAsync<WIPTransferRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, WIPTransferRecordDto dto) =>
        http.PutResultAsync<WIPTransferRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}