using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IBundleTareWeightService
{
    Task<List<BundleTareWeightRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<BundleTareWeightRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(BundleTareWeightRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, BundleTareWeightRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}