using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IMaterialRequestService
{
    Task<List<MaterialRequestDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<MaterialRequestDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<MaterialRequestDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateMaterialRequestDto model);
    Task<bool> UpdateAsync(UpdateMaterialRequestDto model);
    Task<bool> DeleteAsync(int id);
    Task<Result> ApproveAsync(int id, int userId = 1);
    Task<Result> CancelAsync(int id, int userId = 1);
}

