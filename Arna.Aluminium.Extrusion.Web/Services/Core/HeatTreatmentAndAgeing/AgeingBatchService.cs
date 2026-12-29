using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.HeatTreatmentAndAgeing;

public class AgeingBatchService(HttpService http) : IAgeingBatchService
{
    private const string BaseUrl = "api/heat-treatment/ageing-batch";

    public async Task<List<AgeingBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<AgeingBatchRecordDto>>(url) ?? new();
    }

    public async Task<Result<AgeingBatchRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<AgeingBatchRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<AgeingBatchRecordDto>.Failure("AgeingBatch record not found.");

    public Task<Result<int>> CreateAsync(AgeingBatchRecordDto dto) =>
        http.PostResultAsync<AgeingBatchRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, AgeingBatchRecordDto dto) =>
        http.PutResultAsync<AgeingBatchRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}