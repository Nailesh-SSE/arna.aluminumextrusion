using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IReworkResultService
{
    Task<List<ReworkResultRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<ReworkResultRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(ReworkResultRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, ReworkResultRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}