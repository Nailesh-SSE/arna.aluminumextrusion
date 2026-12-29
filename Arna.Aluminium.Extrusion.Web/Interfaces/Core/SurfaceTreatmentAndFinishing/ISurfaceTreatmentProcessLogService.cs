using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.SurfaceTreatmentAndFinishing;

public interface ISurfaceTreatmentProcessLogService
{
    Task<List<SurfaceTreatmentProcessLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<SurfaceTreatmentProcessLogRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(SurfaceTreatmentProcessLogRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, SurfaceTreatmentProcessLogRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}