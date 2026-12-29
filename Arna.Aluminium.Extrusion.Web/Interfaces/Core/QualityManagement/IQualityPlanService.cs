using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityPlanService
{
    Task<List<QualityPlanRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityPlanRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityPlanRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityPlanRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}