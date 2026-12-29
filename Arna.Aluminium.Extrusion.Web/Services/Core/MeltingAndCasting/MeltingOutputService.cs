using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class MeltingOutputService(HttpService http) : IMeltingOutputService
{
    private const string BaseUrl = "api/melting-casting/melting-output";

    public async Task<List<MeltingOutputRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<MeltingOutputRecordDto>>(url) ?? new();
    }

    public async Task<Result<MeltingOutputRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<MeltingOutputRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<MeltingOutputRecordDto>.Failure("MeltingOutput record not found.");

    public Task<Result<int>> CreateAsync(MeltingOutputRecordDto dto) =>
        http.PostResultAsync<MeltingOutputRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, MeltingOutputRecordDto dto) =>
        http.PutResultAsync<MeltingOutputRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}