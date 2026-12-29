using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IGoodsReceiptService
{
    Task<List<GoodsReceiptDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<GoodsReceiptDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateGoodsReceiptDto model);
    Task<bool> UpdateAsync(UpdateGoodsReceiptDto model);
    Task<bool> DeleteAsync(int id);
    Task<bool> PostAsync(int id, int userId = 1);
}

