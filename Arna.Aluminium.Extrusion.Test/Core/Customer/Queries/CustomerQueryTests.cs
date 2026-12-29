using Arna.Aluminium.Extrusion.Application.Core.Customer.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using CustomerEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer;

namespace Arna.Aluminium.Extrusion.Test.Core.Customer.Queries;

public class CustomerQueryTests
{
    [Fact]
    public async Task GetAllCustomersQuery_ShouldReturnCustomersWithJoinedData()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var customer = new CustomerEntity
        {
            BranchId = 1,
            CustomerCode = "CUST-QRY-01",
            BusinessName = "Apex Windows Ltd",
            ContactPersonName = "Prakash Joshi",
            Email = "prakash@apex.com",
            PhoneNo = "9825012345",
            GSTNo = "24AAACJ1234F1Z1",
            IsActive = true,
            IsDelete = false
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        var address = new CustomerDeliveryAddress
        {
            BranchId = 1,
            CustomerId = customer.Id,
            AddressType = "Shipping",
            Address = "Plot 10, Industrial Estate",
            City = "Ahmedabad",
            StateId = 1,
            Country = "India",
            Pincode = "382445",
            IsDefault = true,
            IsActive = true,
            IsDelete = false
        };
        context.CustomerDeliveryAddress.Add(address);
        await context.SaveChangesAsync();

        var handler = new GetAllCustomersQueryHandler(context);
        var result = await handler.Handle(new GetAllCustomersQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(c => c.CustomerCode == "CUST-QRY-01");
        Assert.NotNull(dto);
        Assert.Equal("Apex Windows Ltd", dto.BusinessName);
        Assert.Equal("Arna Aluminium Extrusions Pvt Ltd", dto.BranchName);
        Assert.Single(dto.Addresses);
        Assert.Equal("Plot 10, Industrial Estate", dto.Addresses[0].Address);
    }

    [Fact]
    public async Task GetAllCustomersQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.Customer.AddRange(
            new CustomerEntity { BranchId = 1, CustomerCode = "ACT-CUST", BusinessName = "Active Cust", ContactPersonName = "C1", IsActive = true, IsDelete = false },
            new CustomerEntity { BranchId = 1, CustomerCode = "DEL-CUST", BusinessName = "Deleted Cust", ContactPersonName = "C2", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllCustomersQueryHandler(context);
        var result = await handler.Handle(new GetAllCustomersQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, c => c.CustomerCode == "ACT-CUST");
        Assert.DoesNotContain(result, c => c.CustomerCode == "DEL-CUST");
    }

    [Fact]
    public async Task GetCustomerByIdQuery_WhenExists_ShouldReturnDtoWithDeliveryAddresses()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var customer = new CustomerEntity
        {
            BranchId = 1,
            CustomerCode = "CUST-BYID-01",
            BusinessName = "Single Customer Ltd",
            ContactPersonName = "Kunal Verma",
            IsActive = true,
            IsDelete = false
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        context.CustomerDeliveryAddress.Add(new CustomerDeliveryAddress
        {
            BranchId = 1,
            CustomerId = customer.Id,
            AddressType = "Shipping",
            Address = "Delivery Plant A",
            City = "Baroda",
            StateId = 1,
            Country = "India",
            Pincode = "390001",
            IsDefault = true,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new GetCustomerByIdQueryHandler(context);
        var result = await handler.Handle(new GetCustomerByIdQuery(customer.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("CUST-BYID-01", result.CustomerCode);
        Assert.Equal("Single Customer Ltd", result.BusinessName);
        Assert.Single(result.Addresses);
        Assert.Equal("Baroda", result.Addresses[0].City);
    }

    [Fact]
    public async Task GetCustomerByIdQuery_WhenDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var customer = new CustomerEntity
        {
            BranchId = 1,
            CustomerCode = "DEL-BYID",
            BusinessName = "Deleted Customer",
            ContactPersonName = "C3",
            IsActive = true,
            IsDelete = true
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        var handler = new GetCustomerByIdQueryHandler(context);
        var result = await handler.Handle(new GetCustomerByIdQuery(customer.Id), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCustomerDeliveryAddressesQuery_ShouldReturnAddressesForCustomer()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var customer = new CustomerEntity
        {
            BranchId = 1,
            CustomerCode = "CUST-ADDRS",
            BusinessName = "Multi Address Customer",
            ContactPersonName = "Contact",
            IsActive = true,
            IsDelete = false
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        context.CustomerDeliveryAddress.AddRange(
            new CustomerDeliveryAddress { BranchId = 1, CustomerId = customer.Id, AddressType = "Billing", Address = "HQ Office", City = "Ahmedabad", StateId = 1, Country = "India", Pincode = "380001", IsDefault = true, IsActive = true, IsDelete = false },
            new CustomerDeliveryAddress { BranchId = 1, CustomerId = customer.Id, AddressType = "Shipping", Address = "Site Warehouse", City = "Sanand", StateId = 1, Country = "India", Pincode = "382110", IsDefault = true, IsActive = true, IsDelete = false },
            new CustomerDeliveryAddress { BranchId = 1, CustomerId = customer.Id, AddressType = "Shipping", Address = "Old Site", City = "Sanand", StateId = 1, Country = "India", Pincode = "382110", IsDefault = false, IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetCustomerDeliveryAddressesQueryHandler(context);
        var result = await handler.Handle(new GetCustomerDeliveryAddressesQuery(customer.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(result, a => a.Address == "HQ Office");
        Assert.Contains(result, a => a.Address == "Site Warehouse");
        Assert.DoesNotContain(result, a => a.Address == "Old Site");
    }

    [Fact]
    public async Task GetCustomerByIdQuery_WhenBranchIdMismatched_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var customer = new CustomerEntity
        {
            BranchId = 1,
            CustomerCode = "CUST-COMP1",
            BusinessName = "Branch 1 Customer",
            ContactPersonName = "John",
            IsActive = true,
            IsDelete = false
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        var handler = new GetCustomerByIdQueryHandler(context);
        var resMatch = await handler.Handle(new GetCustomerByIdQuery(customer.Id, 1), CancellationToken.None);
        var resMismatch = await handler.Handle(new GetCustomerByIdQuery(customer.Id, 2), CancellationToken.None);

        Assert.NotNull(resMatch);
        Assert.Null(resMismatch);
    }
}
