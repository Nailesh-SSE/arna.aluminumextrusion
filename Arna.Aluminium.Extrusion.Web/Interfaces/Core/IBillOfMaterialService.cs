using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IBillOfMaterialService
{
    Task<List<BillOfMaterialDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<BillOfMaterialDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateBillOfMaterialDto model);
    Task<bool> UpdateAsync(UpdateBillOfMaterialDto model);
    Task<bool> DeleteAsync(int id);
}
