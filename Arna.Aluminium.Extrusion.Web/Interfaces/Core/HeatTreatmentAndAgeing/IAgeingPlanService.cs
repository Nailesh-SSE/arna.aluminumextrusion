using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;

public interface IAgeingPlanService
{
    Task<List<AgeingPlanRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<AgeingPlanRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(AgeingPlanRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, AgeingPlanRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}