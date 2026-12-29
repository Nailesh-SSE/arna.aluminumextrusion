using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core.QualityManagement;

public class QualityParameterMasterService(HttpService http) : IQualityParameterMasterService
{
    private const string BaseUrl = "api/quality-management/quality-parameter-master";

    public async Task<List<QualityParameterMasterRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>();
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");
        var url = qs.Count > 0 ? $"{BaseUrl}?{string.Join("&", qs)}" : BaseUrl;
        return await http.GetAsync<List<QualityParameterMasterRecordDto>>(url) ?? new();
    }

    public async Task<Result<QualityParameterMasterRecordDto>> GetByIdAsync(int id) =>
        await http.GetAsync<Result<QualityParameterMasterRecordDto>>($"{BaseUrl}/{id}")
        ?? Result<QualityParameterMasterRecordDto>.Failure("QualityParameterMaster record not found.");

    public Task<Result<int>> CreateAsync(QualityParameterMasterRecordDto dto) =>
        http.PostResultAsync<QualityParameterMasterRecordDto, int>(BaseUrl, dto);

    public Task<Result<int>> UpdateAsync(int id, QualityParameterMasterRecordDto dto) =>
        http.PutResultAsync<QualityParameterMasterRecordDto, int>($"{BaseUrl}/{id}", dto);

    public Task<Result<int>> DeleteAsync(int id) =>
        http.DeleteResultAsync<int>($"{BaseUrl}/{id}");
}