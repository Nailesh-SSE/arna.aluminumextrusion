using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IBilletCastMasterService
{
    Task<List<BilletCastMasterRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<BilletCastMasterRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(BilletCastMasterRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, BilletCastMasterRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}