using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingMaterialUsageService
{
    Task<List<PackingMaterialUsageRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingMaterialUsageRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingMaterialUsageRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingMaterialUsageRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}