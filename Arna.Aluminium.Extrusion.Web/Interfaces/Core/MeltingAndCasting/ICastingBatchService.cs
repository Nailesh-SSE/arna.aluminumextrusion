using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface ICastingBatchService
{
    Task<List<CastingBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<CastingBatchRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CastingBatchRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, CastingBatchRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}