using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IFinishedGoodsReceiptItemService
{
    Task<List<FinishedGoodsReceiptItemRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<FinishedGoodsReceiptItemRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(FinishedGoodsReceiptItemRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, FinishedGoodsReceiptItemRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}