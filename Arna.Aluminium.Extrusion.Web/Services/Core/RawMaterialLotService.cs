using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class RawMaterialLotService : IRawMaterialLotService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/rawmateriallot";

    public RawMaterialLotService(HttpService http) => _http = http;

    public async Task<List<RawMaterialLotDto>> GetAllAsync(int branchId = 0, int plantId = 0)
    {
        var queryParams = new List<string>();
        if (branchId > 0) queryParams.Add($"branchId={branchId}");
        if (plantId > 0) queryParams.Add($"plantId={plantId}");

        var url = queryParams.Any() ? $"{BaseUrl}?{string.Join("&", queryParams)}" : BaseUrl;
        return await _http.GetAsync<List<RawMaterialLotDto>>(url) ?? new List<RawMaterialLotDto>();
    }

    public async Task<RawMaterialLotDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<RawMaterialLotDto>($"{BaseUrl}/{id}");
}

