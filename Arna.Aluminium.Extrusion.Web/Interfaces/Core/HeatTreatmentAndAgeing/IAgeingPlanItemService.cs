using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;

public interface IAgeingPlanItemService
{
    Task<List<AgeingPlanItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<AgeingPlanItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(AgeingPlanItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, AgeingPlanItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}