using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class ReworkOrderService(HttpService http) : IReworkOrderService
{
    private const string BaseUrl = "api/quality-management/rework-order";

    public async Task<List<ReworkOrderRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<ReworkOrderRecordDto>>(url) ?? new();
    }

    public async Task<Result<ReworkOrderRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<ReworkOrderRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<ReworkOrderRecordDto>.Failure("ReworkOrder record not found.");

    public Task<Result<int>> CreateAsync(ReworkOrderRecordDto dto) =>
        http.PostResultAsync<ReworkOrderRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, ReworkOrderRecordDto dto) =>
        http.PutResultAsync<ReworkOrderRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}