using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingOrderService
{
    Task<List<PackingOrderRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingOrderRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingOrderRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingOrderRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}