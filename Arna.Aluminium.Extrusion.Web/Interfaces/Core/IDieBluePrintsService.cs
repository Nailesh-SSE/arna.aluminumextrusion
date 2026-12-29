using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IDieBluePrintsService
{
    Task<List<DieBluePrintsDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<DieBluePrintsDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateDieBluePrintsDto model);
    Task<bool> UpdateAsync(UpdateDieBluePrintsDto model);
    Task<bool> DeleteAsync(int id);
}
