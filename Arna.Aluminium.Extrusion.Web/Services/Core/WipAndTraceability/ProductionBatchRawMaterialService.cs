using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class ProductionBatchRawMaterialService(HttpService http) : IProductionBatchRawMaterialService
{
    private const string BaseUrl = "api/wip-traceability/production-batch-raw-material";

    public async Task<List<ProductionBatchRawMaterialRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<ProductionBatchRawMaterialRecordDto>>(url) ?? new();
    }

    public async Task<Result<ProductionBatchRawMaterialRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<ProductionBatchRawMaterialRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<ProductionBatchRawMaterialRecordDto>.Failure("ProductionBatchRawMaterial record not found.");

    public Task<Result<int>> CreateAsync(ProductionBatchRawMaterialRecordDto dto) =>
        http.PostResultAsync<ProductionBatchRawMaterialRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, ProductionBatchRawMaterialRecordDto dto) =>
        http.PutResultAsync<ProductionBatchRawMaterialRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}