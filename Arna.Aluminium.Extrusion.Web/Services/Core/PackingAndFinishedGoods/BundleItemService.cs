using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.PackingAndFinishedGoods;

public class BundleItemService(HttpService http) : IBundleItemService
{
    private const string BaseUrl = "api/packing-finished-goods/bundle-item";

    public async Task<List<BundleItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<BundleItemRecordDto>>(url) ?? new();
    }

    public async Task<Result<BundleItemRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<BundleItemRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<BundleItemRecordDto>.Failure("BundleItem record not found.");

    public Task<Result<int>> CreateAsync(BundleItemRecordDto dto) =>
        http.PostResultAsync<BundleItemRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, BundleItemRecordDto dto) =>
        http.PutResultAsync<BundleItemRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}