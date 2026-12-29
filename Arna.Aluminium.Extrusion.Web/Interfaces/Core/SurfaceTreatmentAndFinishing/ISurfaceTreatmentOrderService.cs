using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.SurfaceTreatmentAndFinishing;

public interface ISurfaceTreatmentOrderService
{
    Task<List<SurfaceTreatmentOrderRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<SurfaceTreatmentOrderRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(SurfaceTreatmentOrderRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, SurfaceTreatmentOrderRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}