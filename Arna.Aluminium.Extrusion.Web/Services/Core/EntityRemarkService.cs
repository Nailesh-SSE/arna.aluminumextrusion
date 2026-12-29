using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class EntityRemarkService : IEntityRemarkService
{
    private readonly HttpService _http;

    public EntityRemarkService(HttpService http) => _http = http;

    public async Task<List<EntityRemarkDto>> GetForEntityAsync(string moduleName, int entityId) =>
        await _http.GetAsync<List<EntityRemarkDto>>($"api/remarks/entity?moduleName={Uri.EscapeDataString(moduleName)}&entityId={entityId}") ?? new();

    public async Task<PagedResult<EntityRemarkDto>> GetPagedAsync(PagedQueryRequest paging, string? moduleName = null, int? entityId = null, int companyId = 0, int branchId = 0, int plantId = 0)
    {
        var qs = new List<string>
        {
            $"pageNumber={paging.PageNumber}",
            $"pageSize={paging.PageSize}"
        };
        if (!string.IsNullOrWhiteSpace(paging.SearchTerm))
            qs.Add($"searchTerm={Uri.EscapeDataString(paging.SearchTerm)}");
        if (!string.IsNullOrWhiteSpace(moduleName))
            qs.Add($"moduleName={Uri.EscapeDataString(moduleName)}");
        if (entityId.HasValue && entityId.Value > 0)
            qs.Add($"entityId={entityId.Value}");
        if (companyId > 0) qs.Add($"companyId={companyId}");
        if (branchId > 0) qs.Add($"branchId={branchId}");
        if (plantId > 0) qs.Add($"plantId={plantId}");

        return await _http.GetAsync<PagedResult<EntityRemarkDto>>($"api/remarks/paged?{string.Join("&", qs)}") ?? new PagedResult<EntityRemarkDto>();
    }

    public Task<Result<int>> CreateAsync(CreateEntityRemarkDto dto) =>
        _http.PostResultAsync<CreateEntityRemarkDto, int>("api/remarks/create", dto);
}
