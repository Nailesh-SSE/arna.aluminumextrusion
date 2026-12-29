using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityInspectionSampleService
{
    Task<List<QualityInspectionSampleRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityInspectionSampleRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityInspectionSampleRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityInspectionSampleRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}