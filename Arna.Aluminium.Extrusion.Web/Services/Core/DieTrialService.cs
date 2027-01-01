using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class DieTrialService : IDieTrialService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/dietrial";

    public DieTrialService(HttpService http) => _http = http;

    public async Task<List<DieTrialDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<DieTrialDto>>(url) ?? new List<DieTrialDto>();
    }

    public async Task<DieTrialDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<DieTrialDto>($"{BaseUrl}/{id}");

    public async Task<int> CreateAsync(CreateDieTrialDto model)
    {
        var res = await _http.PostAsync<CreateDieTrialDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateDieTrialDto model)
    {
        var res = await _http.PostAsync<UpdateDieTrialDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<Result> RecoverAsync(RecoverDieTrialDto model) =>
        await _http.PostAsync<RecoverDieTrialDto, Result>($"{BaseUrl}/update/recover", model)
        ?? Result.Failure("Recovery failed. Refresh and try again.");

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
