using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface INonConformanceService
{
    Task<List<NonConformanceRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<NonConformanceRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(NonConformanceRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, NonConformanceRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}