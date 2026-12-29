using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class MeltingRawMaterialService(HttpService http) : IMeltingRawMaterialService
{
    private const string BaseUrl = "api/melting-casting/melting-raw-material";

    public async Task<List<MeltingRawMaterialRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<MeltingRawMaterialRecordDto>>(url) ?? new();
    }

    public async Task<Result<MeltingRawMaterialRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<MeltingRawMaterialRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<MeltingRawMaterialRecordDto>.Failure("MeltingRawMaterial record not found.");

    public Task<Result<int>> CreateAsync(MeltingRawMaterialRecordDto dto) =>
        http.PostResultAsync<MeltingRawMaterialRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, MeltingRawMaterialRecordDto dto) =>
        http.PutResultAsync<MeltingRawMaterialRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}