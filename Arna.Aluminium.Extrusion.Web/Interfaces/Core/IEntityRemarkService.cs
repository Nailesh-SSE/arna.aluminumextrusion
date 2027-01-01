using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IEntityRemarkService
{
    Task<List<EntityRemarkDto>> GetForEntityAsync(string moduleName, int entityId, string? entityName = null);
    Task<PagedResult<EntityRemarkDto>> GetPagedAsync(
        PagedQueryRequest paging,
        string? moduleName = null,
        int? entityId = null,
        int companyId = 0,
        int branchId = 0,
        int plantId = 0,
        string? entityName = null,
        string? remarkType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null);
    Task<Result<int>> CreateAsync(CreateEntityRemarkDto dto);
}
