using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class WIPTransferReceiptService(HttpService http) : IWIPTransferReceiptService
{
    private const string BaseUrl = "api/wip-traceability/wiptransfer-receipt";

    public async Task<List<WIPTransferReceiptRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<WIPTransferReceiptRecordDto>>(url) ?? new();
    }

    public async Task<Result<WIPTransferReceiptRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<WIPTransferReceiptRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<WIPTransferReceiptRecordDto>.Failure("WIPTransferReceipt record not found.");

    public Task<Result<int>> CreateAsync(WIPTransferReceiptRecordDto dto) =>
        http.PostResultAsync<WIPTransferReceiptRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, WIPTransferReceiptRecordDto dto) =>
        http.PutResultAsync<WIPTransferReceiptRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}