using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IScrapRecoveryService
{
    Task<List<ScrapRecoveryRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<ScrapRecoveryRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(ScrapRecoveryRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, ScrapRecoveryRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}