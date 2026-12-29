using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IMeltingObservationService
{
    Task<List<MeltingObservationRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<MeltingObservationRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(MeltingObservationRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, MeltingObservationRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}