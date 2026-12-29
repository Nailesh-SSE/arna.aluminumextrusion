using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class QualityCheckService : IQualityCheckService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/qualitycheck";

    public QualityCheckService(HttpService http) => _http = http;

    public async Task<List<QualityCheckDto>> GetAllAsync(int branchId = 0, int plantId = 0, string? checkType = null, string? statusCode = null)
    {
        var query = new List<string>();
        if (branchId > 0) query.Add($"branchId={branchId}");
        if (plantId > 0) query.Add($"plantId={plantId}");
        if (!string.IsNullOrWhiteSpace(checkType)) query.Add($"checkType={Uri.EscapeDataString(checkType)}");
        if (!string.IsNullOrWhiteSpace(statusCode)) query.Add($"statusCode={Uri.EscapeDataString(statusCode)}");

        var url = query.Any() ? $"{BaseUrl}?{string.Join("&", query)}" : BaseUrl;
        return await _http.GetAsync<List<QualityCheckDto>>(url) ?? new List<QualityCheckDto>();
    }

    public async Task<QualityCheckDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<QualityCheckDto>($"{BaseUrl}/{id}");

    public async Task<Result> SaveDraftAsync(SaveQualityCheckDraftDto model) =>
        await _http.PostAsync<SaveQualityCheckDraftDto, Result>($"{BaseUrl}/draft", model)
        ?? Result.Failure("Failed to save Quality Check draft.");

    public async Task<Result> ReleaseLinesAsync(ReleaseQualityLinesDto model) =>
        await _http.PostAsync<ReleaseQualityLinesDto, Result>($"{BaseUrl}/release-lines", model)
        ?? Result.Failure("Failed to release selected lines.");

    public async Task<Result<QualityCheckDto>> CompleteAsync(CompleteQualityCheckDto model) =>
        await _http.PostAsync<CompleteQualityCheckDto, Result<QualityCheckDto>>($"{BaseUrl}/complete", model)
        ?? Result<QualityCheckDto>.Failure("Failed to complete Quality Check.");
}

