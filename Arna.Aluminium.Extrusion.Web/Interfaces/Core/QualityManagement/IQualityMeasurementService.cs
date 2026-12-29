using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityMeasurementService
{
    Task<List<QualityMeasurementRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityMeasurementRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityMeasurementRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityMeasurementRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}