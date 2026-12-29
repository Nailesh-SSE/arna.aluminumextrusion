using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IFinishedGoodsReceiptService
{
    Task<List<FinishedGoodsReceiptRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<FinishedGoodsReceiptRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(FinishedGoodsReceiptRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, FinishedGoodsReceiptRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}