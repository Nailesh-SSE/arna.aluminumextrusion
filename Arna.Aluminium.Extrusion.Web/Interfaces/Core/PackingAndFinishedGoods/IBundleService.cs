using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IBundleService
{
    Task<List<BundleRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<BundleRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(BundleRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, BundleRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}