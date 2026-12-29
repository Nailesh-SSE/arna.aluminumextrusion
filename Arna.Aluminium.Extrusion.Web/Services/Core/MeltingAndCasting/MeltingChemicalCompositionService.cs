using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class MeltingChemicalCompositionService(HttpService http) : IMeltingChemicalCompositionService
{
    private const string BaseUrl = "api/melting-casting/melting-chemical-composition";

    public async Task<List<MeltingChemicalCompositionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<MeltingChemicalCompositionRecordDto>>(url) ?? new();
    }

    public async Task<Result<MeltingChemicalCompositionRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<MeltingChemicalCompositionRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<MeltingChemicalCompositionRecordDto>.Failure("MeltingChemicalComposition record not found.");

    public Task<Result<int>> CreateAsync(MeltingChemicalCompositionRecordDto dto) =>
        http.PostResultAsync<MeltingChemicalCompositionRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, MeltingChemicalCompositionRecordDto dto) =>
        http.PutResultAsync<MeltingChemicalCompositionRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}