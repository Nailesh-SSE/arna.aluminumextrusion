using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.MeltingAndCasting;

public class CastingChemicalCompositionService(HttpService http) : ICastingChemicalCompositionService
{
    private const string BaseUrl = "api/melting-casting/casting-chemical-composition";

    public async Task<List<CastingChemicalCompositionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<CastingChemicalCompositionRecordDto>>(url) ?? new();
    }

    public async Task<Result<CastingChemicalCompositionRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<CastingChemicalCompositionRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<CastingChemicalCompositionRecordDto>.Failure("CastingChemicalComposition record not found.");

    public Task<Result<int>> CreateAsync(CastingChemicalCompositionRecordDto dto) =>
        http.PostResultAsync<CastingChemicalCompositionRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, CastingChemicalCompositionRecordDto dto) =>
        http.PutResultAsync<CastingChemicalCompositionRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}