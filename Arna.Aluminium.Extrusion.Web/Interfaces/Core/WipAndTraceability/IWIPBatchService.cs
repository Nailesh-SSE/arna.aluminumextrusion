using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IWIPBatchService
{
    Task<List<WIPBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0, int beforeId = int.MaxValue, int pageSize = 50);
    Task<Result<WIPBatchRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(WIPBatchRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, WIPBatchRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}
