using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.PackingAndFinishedGoods;

public class PackingSpecificationService(HttpService http) : IPackingSpecificationService
{
    private const string BaseUrl = "api/packing-finished-goods/packing-specification";

    public async Task<List<PackingSpecificationRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<PackingSpecificationRecordDto>>(url) ?? new();
    }

    public async Task<Result<PackingSpecificationRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<PackingSpecificationRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<PackingSpecificationRecordDto>.Failure("PackingSpecification record not found.");

    public Task<Result<int>> CreateAsync(PackingSpecificationRecordDto dto) =>
        http.PostResultAsync<PackingSpecificationRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, PackingSpecificationRecordDto dto) =>
        http.PutResultAsync<PackingSpecificationRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}