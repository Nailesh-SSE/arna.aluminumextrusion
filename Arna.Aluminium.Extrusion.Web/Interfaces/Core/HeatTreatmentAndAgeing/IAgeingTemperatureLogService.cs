using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.HeatTreatmentAndAgeing;

public interface IAgeingTemperatureLogService
{
    Task<List<AgeingTemperatureLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<AgeingTemperatureLogRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(AgeingTemperatureLogRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, AgeingTemperatureLogRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}