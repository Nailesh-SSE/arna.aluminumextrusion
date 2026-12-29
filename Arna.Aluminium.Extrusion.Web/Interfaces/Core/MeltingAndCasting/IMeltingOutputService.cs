using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IMeltingOutputService
{
    Task<List<MeltingOutputRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<MeltingOutputRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(MeltingOutputRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, MeltingOutputRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}