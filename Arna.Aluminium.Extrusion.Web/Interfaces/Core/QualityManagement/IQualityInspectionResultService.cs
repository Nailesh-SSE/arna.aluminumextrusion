using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityInspectionResultService
{
    Task<List<QualityInspectionResultRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityInspectionResultRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityInspectionResultRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityInspectionResultRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}