using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingSpecificationService
{
    Task<List<PackingSpecificationRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingSpecificationRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingSpecificationRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingSpecificationRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}