using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IMaterialReservationService
{
    Task<List<MaterialReservationDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<MaterialReservationDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<List<PendingMaterialAllocationDto>> GetPendingAllocationsAsync(int branchId = 0, int plantId = 0);
    Task<MaterialReservationDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateMaterialReservationDto model);
    Task<bool> CancelAsync(int id);
    Task<Result> AutoAllocateAsync(int materialRequestItemId, int branchId = 0, int plantId = 0);
}

