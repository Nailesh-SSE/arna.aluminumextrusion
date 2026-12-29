using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface ICastingRejectionService
{
    Task<List<CastingRejectionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<CastingRejectionRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CastingRejectionRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, CastingRejectionRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}