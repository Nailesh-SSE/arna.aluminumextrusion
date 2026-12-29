using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IMeltingRawMaterialService
{
    Task<List<MeltingRawMaterialRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<MeltingRawMaterialRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(MeltingRawMaterialRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, MeltingRawMaterialRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}