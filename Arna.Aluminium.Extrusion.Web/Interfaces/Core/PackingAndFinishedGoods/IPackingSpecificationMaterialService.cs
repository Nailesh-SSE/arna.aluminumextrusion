using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingSpecificationMaterialService
{
    Task<List<PackingSpecificationMaterialRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingSpecificationMaterialRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingSpecificationMaterialRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingSpecificationMaterialRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}