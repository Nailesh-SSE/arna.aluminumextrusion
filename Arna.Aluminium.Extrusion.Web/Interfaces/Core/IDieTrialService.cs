using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IDieTrialService
{
    Task<List<DieTrialDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<DieTrialDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateDieTrialDto model);
    Task<bool> UpdateAsync(UpdateDieTrialDto model);
    Task<Arna.Aluminium.Extrusion.Share.Models.Result> RecoverAsync(RecoverDieTrialDto model);
    Task<bool> DeleteAsync(int id);
}
