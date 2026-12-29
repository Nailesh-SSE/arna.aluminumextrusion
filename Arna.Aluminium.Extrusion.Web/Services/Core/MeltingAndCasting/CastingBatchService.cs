using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class CastingBatchService(HttpService http) : ICastingBatchService
{
    private const string BaseUrl = "api/melting-casting/casting-batch";

    public async Task<List<CastingBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<CastingBatchRecordDto>>(url) ?? new();
    }

    public async Task<Result<CastingBatchRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<CastingBatchRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<CastingBatchRecordDto>.Failure("CastingBatch record not found.");

    public Task<Result<int>> CreateAsync(CastingBatchRecordDto dto) =>
        http.PostResultAsync<CastingBatchRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, CastingBatchRecordDto dto) =>
        http.PutResultAsync<CastingBatchRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}