using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class HomogenizationBatchItemService(HttpService http) : IHomogenizationBatchItemService
{
    private const string BaseUrl = "api/melting-casting/homogenization-batch-item";

    public async Task<List<HomogenizationBatchItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<HomogenizationBatchItemRecordDto>>(url) ?? new();
    }

    public async Task<Result<HomogenizationBatchItemRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<HomogenizationBatchItemRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<HomogenizationBatchItemRecordDto>.Failure("HomogenizationBatchItem record not found.");

    public Task<Result<int>> CreateAsync(HomogenizationBatchItemRecordDto dto) =>
        http.PostResultAsync<HomogenizationBatchItemRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, HomogenizationBatchItemRecordDto dto) =>
        http.PutResultAsync<HomogenizationBatchItemRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}