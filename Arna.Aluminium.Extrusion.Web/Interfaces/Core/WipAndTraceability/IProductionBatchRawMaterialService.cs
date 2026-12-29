using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.WipAndTraceability;

public interface IProductionBatchRawMaterialService
{
    Task<List<ProductionBatchRawMaterialRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<ProductionBatchRawMaterialRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(ProductionBatchRawMaterialRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, ProductionBatchRawMaterialRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}