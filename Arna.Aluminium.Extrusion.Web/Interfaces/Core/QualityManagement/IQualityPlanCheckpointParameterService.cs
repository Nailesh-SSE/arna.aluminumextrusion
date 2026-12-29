using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityPlanCheckpointParameterService
{
    Task<List<QualityPlanCheckpointParameterRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityPlanCheckpointParameterRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityPlanCheckpointParameterRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityPlanCheckpointParameterRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}