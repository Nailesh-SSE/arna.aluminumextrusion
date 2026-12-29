using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityPlanCheckpointService
{
    Task<List<QualityPlanCheckpointRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityPlanCheckpointRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityPlanCheckpointRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityPlanCheckpointRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}