using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class HomogenizationTemperatureLogService(HttpService http) : IHomogenizationTemperatureLogService
{
    private const string BaseUrl = "api/melting-casting/homogenization-temperature-log";

    public async Task<List<HomogenizationTemperatureLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<HomogenizationTemperatureLogRecordDto>>(url) ?? new();
    }

    public async Task<Result<HomogenizationTemperatureLogRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<HomogenizationTemperatureLogRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<HomogenizationTemperatureLogRecordDto>.Failure("HomogenizationTemperatureLog record not found.");

    public Task<Result<int>> CreateAsync(HomogenizationTemperatureLogRecordDto dto) =>
        http.PostResultAsync<HomogenizationTemperatureLogRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, HomogenizationTemperatureLogRecordDto dto) =>
        http.PutResultAsync<HomogenizationTemperatureLogRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}