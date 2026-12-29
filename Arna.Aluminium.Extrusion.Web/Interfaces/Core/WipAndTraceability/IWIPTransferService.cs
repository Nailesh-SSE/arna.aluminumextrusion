using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IWIPTransferService
{
    Task<List<WIPTransferRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<WIPTransferRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(WIPTransferRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, WIPTransferRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}