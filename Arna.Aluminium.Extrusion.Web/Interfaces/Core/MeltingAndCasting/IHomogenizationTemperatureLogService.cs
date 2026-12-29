using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IHomogenizationTemperatureLogService
{
    Task<List<HomogenizationTemperatureLogRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<HomogenizationTemperatureLogRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(HomogenizationTemperatureLogRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, HomogenizationTemperatureLogRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}