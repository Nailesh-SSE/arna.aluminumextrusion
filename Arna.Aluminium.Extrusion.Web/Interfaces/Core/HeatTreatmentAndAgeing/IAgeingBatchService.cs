using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;

public interface IAgeingBatchService
{
    Task<List<AgeingBatchRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<AgeingBatchRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(AgeingBatchRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, AgeingBatchRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}