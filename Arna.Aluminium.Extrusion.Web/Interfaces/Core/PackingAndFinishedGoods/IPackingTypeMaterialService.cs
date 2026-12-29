using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingTypeMaterialService
{
    Task<List<PackingTypeMaterialRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingTypeMaterialRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingTypeMaterialRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingTypeMaterialRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}