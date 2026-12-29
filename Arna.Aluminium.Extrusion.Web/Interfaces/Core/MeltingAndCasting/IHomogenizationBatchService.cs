using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IHomogenizationBatchService
{
    Task<List<HomogenizationBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<HomogenizationBatchRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(HomogenizationBatchRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, HomogenizationBatchRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}