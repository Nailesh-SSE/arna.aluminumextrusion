using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class MaterialReservationService : IMaterialReservationService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/materialreservation";

    public MaterialReservationService(HttpService http) => _http = http;

    public async Task<List<MaterialReservationDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<MaterialReservationDto>>(url) ?? new List<MaterialReservationDto>();
    }

    public async Task<PagedResult<MaterialReservationDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0)
    {
        var q = new List<string> { $"pageNumber={paging.NormalizedPageNumber}", $"pageSize={paging.NormalizedPageSize}" };
        if (branchId > 0) q.Add($"branchId={branchId}");
        if (plantId > 0) q.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(paging.SearchTerm)) q.Add($"searchTerm={System.Uri.EscapeDataString(paging.SearchTerm)}");
        if (!string.IsNullOrWhiteSpace(paging.SortBy)) q.Add($"sortBy={System.Uri.EscapeDataString(paging.SortBy)}");
        if (paging.SortDescending) q.Add("sortDescending=true");
        return await _http.GetAsync<PagedResult<MaterialReservationDto>>($"{BaseUrl}/paged?{string.Join("&", q)}") ?? new PagedResult<MaterialReservationDto>();
    }

    public async Task<List<PendingMaterialAllocationDto>> GetPendingAllocationsAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}/pending?{string.Join("&", queryParams)}" : $"{BaseUrl}/pending";
        return await _http.GetAsync<List<PendingMaterialAllocationDto>>(url) ?? new List<PendingMaterialAllocationDto>();
    }

    public async Task<MaterialReservationDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<MaterialReservationDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateMaterialReservationDto model)
    {
        var res = await _http.PostAsync<CreateMaterialReservationDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> CancelAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/cancel/{id}", new { });
        return res?.IsSuccess ?? false;
    }

    public async Task<Result> AutoAllocateAsync(int materialRequestItemId, int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}/auto-allocate/{materialRequestItemId}?{string.Join("&", queryParams)}" : $"{BaseUrl}/auto-allocate/{materialRequestItemId}";
        return await _http.PostAsync<object, Result>(url, new { }) ?? Result.Failure("Failed to communicate with reservation service.");
    }
}

