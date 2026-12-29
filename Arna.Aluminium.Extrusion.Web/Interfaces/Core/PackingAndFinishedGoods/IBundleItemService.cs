using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IBundleItemService
{
    Task<List<BundleItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<BundleItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(BundleItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, BundleItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}