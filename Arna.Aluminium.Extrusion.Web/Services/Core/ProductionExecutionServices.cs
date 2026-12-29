using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

internal static class ProdExecHttpHelper
{
    internal static string BuildUrl(string baseUrl, int branchId, int plantId)
    {
        var q = new List<string>();
        if (branchId > 0) q.Add($"branchId={branchId}");
        if (plantId > 0) q.Add($"plantId={plantId}");
        return q.Any() ? $"{baseUrl}?{string.Join("&", q)}" : baseUrl;
    }

    internal static string BuildPagedUrl(string baseUrl, PagedQueryRequest paging, int branchId, int plantId)
    {
        var q = new List<string> { $"pageNumber={paging.NormalizedPageNumber}", $"pageSize={paging.NormalizedPageSize}" };
        if (branchId > 0) q.Add($"branchId={branchId}");
        if (plantId > 0) q.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(paging.SearchTerm)) q.Add($"searchTerm={System.Uri.EscapeDataString(paging.SearchTerm)}");
        if (!string.IsNullOrWhiteSpace(paging.SortBy)) q.Add($"sortBy={System.Uri.EscapeDataString(paging.SortBy)}");
        if (paging.SortDescending) q.Add("sortDescending=true");
        return $"{baseUrl}/paged?{string.Join("&", q)}";
    }
}

public class ProductionOperationService : IProductionOperationService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/productionoperation";
    public ProductionOperationService(HttpService http) => _http = http;

    public async Task<List<ProductionOperationDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<ProductionOperationDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<ProductionOperationDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<ProductionOperationDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<ProductionOperationDto?> GetByIdAsync(int id) => await _http.GetAsync<ProductionOperationDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateProductionOperationDto model) =>
        _http.PostResultAsync<CreateProductionOperationDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateProductionOperationDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
    public async Task<JobCardBilletContextDto?> GetJobCardBilletContextAsync(int jobCardId) =>
        await _http.GetAsync<JobCardBilletContextDto>($"{BaseUrl}/workflow/jobcard/{jobCardId}");
    public async Task<HeatingContextDto?> GetHeatingContextAsync(int materialIssueId, int? excludeChargeId = null) =>
        await _http.GetAsync<HeatingContextDto>($"{BaseUrl}/workflow/heating-context?materialIssueId={materialIssueId}{(excludeChargeId.HasValue ? $"&excludeChargeId={excludeChargeId.Value}" : "")}");
    public async Task<ExtrusionContextDto?> GetExtrusionContextAsync(int productionOperationId, int? excludeRunId = null) =>
        await _http.GetAsync<ExtrusionContextDto>($"{BaseUrl}/workflow/extrusion-context?productionOperationId={productionOperationId}{(excludeRunId.HasValue ? $"&excludeRunId={excludeRunId.Value}" : "")}");
    public async Task<CoolingContextDto?> GetCoolingContextAsync(int extrusionRunId, int? excludeCoolingId = null) =>
        await _http.GetAsync<CoolingContextDto>($"{BaseUrl}/workflow/cooling-context?extrusionRunId={extrusionRunId}{(excludeCoolingId.HasValue ? $"&excludeCoolingId={excludeCoolingId.Value}" : "")}");
    public async Task<StretchingContextDto?> GetStretchingContextAsync(int extrusionRunId, int? excludeStretchingId = null) =>
        await _http.GetAsync<StretchingContextDto>($"{BaseUrl}/workflow/stretching-context?extrusionRunId={extrusionRunId}{(excludeStretchingId.HasValue ? $"&excludeStretchingId={excludeStretchingId.Value}" : "")}");
    public async Task<CuttingContextDto?> GetCuttingContextAsync(int productionOperationId, int? excludeCuttingId = null) =>
        await _http.GetAsync<CuttingContextDto>($"{BaseUrl}/workflow/cutting-context?productionOperationId={productionOperationId}{(excludeCuttingId.HasValue ? $"&excludeCuttingId={excludeCuttingId.Value}" : "")}");
    public async Task<OutputRejectionContextDto?> GetOutputRejectionContextAsync(int productionOperationId, int productionBatchId, int? excludeOutputId = null, int? excludeRejectionId = null) =>
        await _http.GetAsync<OutputRejectionContextDto>($"{BaseUrl}/workflow/output-context?productionOperationId={productionOperationId}&productionBatchId={productionBatchId}{(excludeOutputId.HasValue ? $"&excludeOutputId={excludeOutputId.Value}" : "")}{(excludeRejectionId.HasValue ? $"&excludeRejectionId={excludeRejectionId.Value}" : "")}");

    public Task<Result> ClaimStageTaskAsync(string stageType, int recordId, int userId = 0) =>
        _http.PostResultAsync("api/stageclaim/claim", new ClaimStageTaskDto { StageType = stageType, RecordId = recordId, UserId = userId });

    public Task<Result> ReleaseStageTaskClaimAsync(string stageType, int recordId, int userId = 0) =>
        _http.PostResultAsync("api/stageclaim/release", new ClaimStageTaskDto { StageType = stageType, RecordId = recordId, UserId = userId });
}

public class JobCardService : IJobCardService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/jobcard";
    public JobCardService(HttpService http) => _http = http;

    public async Task<List<JobCardDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<JobCardDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<JobCardDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<JobCardDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<JobCardDto?> GetByIdAsync(int id) => await _http.GetAsync<JobCardDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateJobCardDto model) =>
        _http.PostResultAsync<CreateJobCardDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateJobCardDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class BilletHeatingChargeService : IBilletHeatingChargeService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/billetheating";
    public BilletHeatingChargeService(HttpService http) => _http = http;

    public async Task<List<BilletHeatingChargeDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<BilletHeatingChargeDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<BilletHeatingChargeDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<BilletHeatingChargeDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<BilletHeatingChargeDto?> GetByIdAsync(int id) => await _http.GetAsync<BilletHeatingChargeDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateBilletHeatingChargeDto model) =>
        _http.PostResultAsync<CreateBilletHeatingChargeDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateBilletHeatingChargeDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class ExtrusionRunService : IExtrusionRunService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/extrusionrun";
    public ExtrusionRunService(HttpService http) => _http = http;

    public async Task<List<ExtrusionRunDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<ExtrusionRunDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<ExtrusionRunDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<ExtrusionRunDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<ExtrusionRunDto?> GetByIdAsync(int id) => await _http.GetAsync<ExtrusionRunDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateExtrusionRunDto model) =>
        _http.PostResultAsync<CreateExtrusionRunDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateExtrusionRunDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class CoolingLogService : ICoolingLogService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/coolinglog";
    public CoolingLogService(HttpService http) => _http = http;

    public async Task<List<CoolingLogDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<CoolingLogDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<CoolingLogDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<CoolingLogDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<CoolingLogDto?> GetByIdAsync(int id) => await _http.GetAsync<CoolingLogDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateCoolingLogDto model) =>
        _http.PostResultAsync<CreateCoolingLogDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateCoolingLogDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class StretchingLogService : IStretchingLogService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/stretchinglog";
    public StretchingLogService(HttpService http) => _http = http;

    public async Task<List<StretchingLogDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<StretchingLogDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<StretchingLogDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<StretchingLogDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<StretchingLogDto?> GetByIdAsync(int id) => await _http.GetAsync<StretchingLogDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateStretchingLogDto model) =>
        _http.PostResultAsync<CreateStretchingLogDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateStretchingLogDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class ProductionBatchService : IProductionBatchService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/productionbatch";
    public ProductionBatchService(HttpService http) => _http = http;

    public async Task<List<ProductionBatchDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<ProductionBatchDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<ProductionBatchDto?> GetByIdAsync(int id) => await _http.GetAsync<ProductionBatchDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateProductionBatchDto model) =>
        _http.PostResultAsync<CreateProductionBatchDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateProductionBatchDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class CuttingLogService : ICuttingLogService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/cuttinglog";
    public CuttingLogService(HttpService http) => _http = http;

    public async Task<List<CuttingLogDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<CuttingLogDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<CuttingLogDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<CuttingLogDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<CuttingLogDto?> GetByIdAsync(int id) => await _http.GetAsync<CuttingLogDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateCuttingLogDto model) =>
        _http.PostResultAsync<CreateCuttingLogDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateCuttingLogDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class ProductionOutputService : IProductionOutputService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/productionoutput";
    public ProductionOutputService(HttpService http) => _http = http;

    public async Task<List<ProductionOutputDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<ProductionOutputDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<ProductionOutputDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<ProductionOutputDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public async Task<ProductionOutputDto?> GetByIdAsync(int id) => await _http.GetAsync<ProductionOutputDto>($"{BaseUrl}/{id}");
    public Task<Result<int>> CreateAsync(CreateProductionOutputDto model) =>
        _http.PostResultAsync<CreateProductionOutputDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateProductionOutputDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}

public class ProductionRejectionService : IProductionRejectionService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/productionrejection";
    public ProductionRejectionService(HttpService http) => _http = http;

    public async Task<List<ProductionRejectionDto>> GetAllAsync(int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<List<ProductionRejectionDto>>(ProdExecHttpHelper.BuildUrl(BaseUrl, branchId, plantId)) ?? new();
    public async Task<PagedResult<ProductionRejectionDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0) =>
        await _http.GetAsync<PagedResult<ProductionRejectionDto>>(ProdExecHttpHelper.BuildPagedUrl(BaseUrl, paging, branchId, plantId)) ?? new();
    public Task<Result<int>> CreateAsync(CreateProductionRejectionDto model) =>
        _http.PostResultAsync<CreateProductionRejectionDto, int>($"{BaseUrl}/create", model);
    public Task<Result> UpdateAsync(UpdateProductionRejectionDto model) =>
        _http.PostResultAsync($"{BaseUrl}/update", model);
    public async Task<bool> DeleteAsync(int id) =>
        (await _http.PostResultAsync($"{BaseUrl}/delete/{id}", new { })).IsSuccess;
}
