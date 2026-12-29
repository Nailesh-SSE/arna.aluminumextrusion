using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class MeltingObservationService(HttpService http) : IMeltingObservationService
{
    private const string BaseUrl = "api/melting-casting/melting-observation";

    public async Task<List<MeltingObservationRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<MeltingObservationRecordDto>>(url) ?? new();
    }

    public async Task<Result<MeltingObservationRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<MeltingObservationRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<MeltingObservationRecordDto>.Failure("MeltingObservation record not found.");

    public Task<Result<int>> CreateAsync(MeltingObservationRecordDto dto) =>
        http.PostResultAsync<MeltingObservationRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, MeltingObservationRecordDto dto) =>
        http.PutResultAsync<MeltingObservationRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}