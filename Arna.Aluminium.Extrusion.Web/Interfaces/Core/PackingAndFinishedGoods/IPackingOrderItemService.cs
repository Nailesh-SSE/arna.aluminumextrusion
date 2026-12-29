using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingOrderItemService
{
    Task<List<PackingOrderItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingOrderItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingOrderItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingOrderItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}