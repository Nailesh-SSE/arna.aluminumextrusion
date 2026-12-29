using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.SurfaceTreatmentAndFinishing;

public interface ISurfaceTreatmentItemService
{
    Task<List<SurfaceTreatmentItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<SurfaceTreatmentItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(SurfaceTreatmentItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, SurfaceTreatmentItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}