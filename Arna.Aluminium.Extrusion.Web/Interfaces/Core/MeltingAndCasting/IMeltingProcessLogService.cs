using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IMeltingProcessLogService
{
    Task<List<MeltingProcessLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<MeltingProcessLogRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(MeltingProcessLogRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, MeltingProcessLogRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}