using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class InwardReturnService : IInwardReturnService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/inwardreturn";

    public InwardReturnService(HttpService http) => _http = http;

    public async Task<List<InwardReturnDto>> GetAllAsync(int branchId = 0, int plantId = 0, string? returnType = null, string? statusCode = null)
    {
        var query = new List<string>();
        if (branchId > 0) query.Add($"branchId={branchId}");
        if (plantId > 0) query.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(returnType)) query.Add($"returnType={Uri.EscapeDataString(returnType)}");
        if (!string.IsNullOrWhiteSpace(statusCode)) query.Add($"statusCode={Uri.EscapeDataString(statusCode)}");

        var url = query.Any() ? $"{BaseUrl}?{string.Join("&", query)}" : BaseUrl;
        return await _http.GetAsync<List<InwardReturnDto>>(url) ?? new List<InwardReturnDto>();
    }

    public async Task<InwardReturnDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<InwardReturnDto>($"{BaseUrl}/{id}");

    public async Task<Result<InwardReturnDto>> CreateAsync(CreateInwardReturnDto model) =>
        await _http.PostAsync<CreateInwardReturnDto, Result<InwardReturnDto>>($"{BaseUrl}/create", model)
        ?? Result<InwardReturnDto>.Failure("Failed to create Inward Return.");

    public async Task<Result> ApproveAsync(ApproveInwardReturnDto model) =>
        await _http.PostAsync<ApproveInwardReturnDto, Result>($"{BaseUrl}/approve", model)
        ?? Result.Failure("Failed to approve Inward Return.");

    public async Task<Result> DispatchAsync(DispatchInwardReturnDto model) =>
        await _http.PostAsync<DispatchInwardReturnDto, Result>($"{BaseUrl}/dispatch", model)
        ?? Result.Failure("Failed to mark Inward Return dispatched.");

    public async Task<Result> MarkReplacedAsync(MarkInwardReturnReplacedDto model) =>
        await _http.PostAsync<MarkInwardReturnReplacedDto, Result>($"{BaseUrl}/replace", model)
        ?? Result.Failure("Failed to mark Inward Return replaced.");

    public async Task<Result> CancelAsync(CancelInwardReturnDto model) =>
        await _http.PostAsync<CancelInwardReturnDto, Result>($"{BaseUrl}/cancel", model)
        ?? Result.Failure("Failed to cancel Inward Return.");
}

