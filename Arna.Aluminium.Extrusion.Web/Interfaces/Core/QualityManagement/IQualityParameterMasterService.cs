using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IQualityParameterMasterService
{
    Task<List<QualityParameterMasterRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<QualityParameterMasterRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(QualityParameterMasterRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, QualityParameterMasterRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}