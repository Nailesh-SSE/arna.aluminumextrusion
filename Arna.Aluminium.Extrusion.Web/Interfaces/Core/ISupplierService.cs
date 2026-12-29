using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync(int branchId = 0);
    Task<SupplierDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateSupplierDto model);
    Task<bool> UpdateAsync(UpdateSupplierDto model);
    Task<bool> DeleteAsync(int id);
}

