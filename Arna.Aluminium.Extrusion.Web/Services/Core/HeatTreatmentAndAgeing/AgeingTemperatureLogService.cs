using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.HeatTreatmentAndAgeing;

public class AgeingTemperatureLogService(HttpService http) : IAgeingTemperatureLogService
{
    private const string BaseUrl = "api/heat-treatment/ageing-temperature-log";

    public async Task<List<AgeingTemperatureLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<AgeingTemperatureLogRecordDto>>(url) ?? new();
    }

    public async Task<Result<AgeingTemperatureLogRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<AgeingTemperatureLogRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<AgeingTemperatureLogRecordDto>.Failure("AgeingTemperatureLog record not found.");

    public Task<Result<int>> CreateAsync(AgeingTemperatureLogRecordDto dto) =>
        http.PostResultAsync<AgeingTemperatureLogRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, AgeingTemperatureLogRecordDto dto) =>
        http.PutResultAsync<AgeingTemperatureLogRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}