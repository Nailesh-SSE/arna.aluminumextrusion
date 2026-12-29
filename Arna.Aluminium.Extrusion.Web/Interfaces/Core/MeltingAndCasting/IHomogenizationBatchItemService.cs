using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IHomogenizationBatchItemService
{
    Task<List<HomogenizationBatchItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<HomogenizationBatchItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(HomogenizationBatchItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, HomogenizationBatchItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}