using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IWIPTransferReceiptService
{
    Task<List<WIPTransferReceiptRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<WIPTransferReceiptRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(WIPTransferReceiptRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, WIPTransferReceiptRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}