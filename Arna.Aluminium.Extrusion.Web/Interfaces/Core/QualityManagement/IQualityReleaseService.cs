using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityReleaseService
{
    Task<List<QualityReleaseRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityReleaseRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityReleaseRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityReleaseRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}