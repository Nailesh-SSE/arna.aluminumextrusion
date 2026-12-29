using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IBatchGenealogyService
{
    Task<List<BatchGenealogyRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<BatchGenealogyRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(BatchGenealogyRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, BatchGenealogyRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}