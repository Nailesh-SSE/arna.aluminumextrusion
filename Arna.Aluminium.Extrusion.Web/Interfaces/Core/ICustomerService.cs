using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync(int branchId = 0);
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<List<CustomerDeliveryAddressDto>> GetAddressesAsync(int customerId);
    Task<int> CreateAsync(CreateCustomerDto model);
    Task<bool> UpdateAsync(UpdateCustomerDto model);
    Task<bool> DeleteAsync(int id);
    Task<int> CreateAddressAsync(CreateCustomerDeliveryAddressDto model);
    Task<bool> UpdateAddressAsync(UpdateCustomerDeliveryAddressDto model);
    Task<bool> DeleteAddressAsync(int id);
}
