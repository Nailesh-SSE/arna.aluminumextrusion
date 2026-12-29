using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IProductionQualityCheckService
{
    Task<List<ProductionQualityCheckRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<ProductionQualityCheckRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(ProductionQualityCheckRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, ProductionQualityCheckRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}