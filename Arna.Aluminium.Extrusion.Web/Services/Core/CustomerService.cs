using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class CustomerService : ICustomerService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/customer";

    public CustomerService(HttpService http) => _http = http;

    public async Task<List<CustomerDto>> GetAllAsync(int branchId = 0)
    {
        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        return await _http.GetAsync<List<CustomerDto>>(url) ?? new List<CustomerDto>();
    }

    public async Task<CustomerDto?> GetByIdAsync(int id) =>
        await _http.GetAsync<CustomerDto>($"{BaseUrl}/{id}");

    public async Task<List<CustomerDeliveryAddressDto>> GetAddressesAsync(int customerId) =>
        await _http.GetAsync<List<CustomerDeliveryAddressDto>>($"{BaseUrl}/{customerId}/addresses") ?? new List<CustomerDeliveryAddressDto>();

    public async Task<int> CreateAsync(CreateCustomerDto model)
    {
        var res = await _http.PostAsync<CreateCustomerDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateCustomerDto model)
    {
        var res = await _http.PostAsync<UpdateCustomerDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }

    public async Task<int> CreateAddressAsync(CreateCustomerDeliveryAddressDto model)
    {
        var res = await _http.PostAsync<CreateCustomerDeliveryAddressDto, Result<int>>($"{BaseUrl}/address/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAddressAsync(UpdateCustomerDeliveryAddressDto model)
    {
        var res = await _http.PostAsync<UpdateCustomerDeliveryAddressDto, Result>($"{BaseUrl}/address/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAddressAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/address/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
