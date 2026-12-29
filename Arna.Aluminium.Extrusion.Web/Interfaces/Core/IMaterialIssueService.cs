using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IMaterialIssueService
{
    Task<List<MaterialIssueDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<MaterialIssueDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<MaterialIssueDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateMaterialIssueDto model);
    Task<bool> UpdateAsync(UpdateMaterialIssueDto model);
    Task<bool> DeleteAsync(int id);
    Task<bool> PostAsync(int id, int userId = 1);
}

