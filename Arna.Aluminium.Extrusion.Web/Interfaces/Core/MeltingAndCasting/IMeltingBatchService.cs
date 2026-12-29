using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IMeltingBatchService
{
    Task<List<MeltingBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<MeltingBatchRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(MeltingBatchRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, MeltingBatchRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}