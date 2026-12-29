using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;

public interface IAgeingBatchItemService
{
    Task<List<AgeingBatchItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<AgeingBatchItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(AgeingBatchItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, AgeingBatchItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}