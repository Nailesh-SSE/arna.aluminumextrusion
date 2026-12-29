using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IDiePreparationService
{
    Task<List<DiePreparationDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<DiePreparationDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateDiePreparationDto model);
    Task<bool> UpdateAsync(UpdateDiePreparationDto model);
    Task<bool> DeleteAsync(int id);
}
