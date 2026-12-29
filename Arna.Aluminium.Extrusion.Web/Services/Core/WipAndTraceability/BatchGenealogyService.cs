using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.WipAndTraceability;

public class BatchGenealogyService(HttpService http) : IBatchGenealogyService
{
    private const string BaseUrl = "api/wip-traceability/batch-genealogy";

    public async Task<List<BatchGenealogyRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<BatchGenealogyRecordDto>>(url) ?? new();
    }

    public async Task<Result<BatchGenealogyRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<BatchGenealogyRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<BatchGenealogyRecordDto>.Failure("BatchGenealogy record not found.");

    public Task<Result<int>> CreateAsync(BatchGenealogyRecordDto dto) =>
        http.PostResultAsync<BatchGenealogyRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, BatchGenealogyRecordDto dto) =>
        http.PutResultAsync<BatchGenealogyRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}