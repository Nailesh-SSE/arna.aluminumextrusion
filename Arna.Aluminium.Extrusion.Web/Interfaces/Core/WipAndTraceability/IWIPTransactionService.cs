using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IWIPTransactionService
{
    Task<List<WIPTransactionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<WIPTransactionRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(WIPTransactionRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, WIPTransactionRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}