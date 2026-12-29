using Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Customer.Commands;

public class CustomerCommandTests
{
    [Fact]
    public async Task CreateCustomer_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCustomerCommandHandler(context);

        var dto = new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "National Architectural Systems",
            ContactPersonName = "Vikram Shah",
            CustomerCode = "CUST-NAS-01",
            Email = "vikram@nas.com",
            PhoneNo = "+91 9898989898",
            GSTNo = "24AABCN1234F1Z0",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateCustomerCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.Customer.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("National Architectural Systems", saved.BusinessName);
        Assert.Equal("CUST-NAS-01", saved.CustomerCode);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateCustomer_WithDuplicateCodeWithinSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCustomerCommandHandler(context);

        var dto1 = new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "First Branch",
            ContactPersonName = "Person 1",
            CustomerCode = "CUST-DUP-01",
            Email = "dup1@customer.com",
            PhoneNo = "+91 9999999991",
            GSTNo = "24AABCN1234F1Z1",
            CreatedBy = 1
        };
        await handler.Handle(new CreateCustomerCommand(dto1), CancellationToken.None);

        var dto2 = new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "Second Branch",
            ContactPersonName = "Person 2",
            CustomerCode = "CUST-DUP-01",
            Email = "dup2@customer.com",
            PhoneNo = "+91 9999999992",
            GSTNo = "24AABCN1234F1Z2",
            CreatedBy = 1
        };
        var result = await handler.Handle(new CreateCustomerCommand(dto2), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task CreateCustomer_WithSameCodeInDifferentBranch_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        
        // Add branch 2
        context.Branch.Add(new Branch
        {
            Id = 2,
            Name = "Second Test Branch",
            IsActive = true,
            CreatedBy = 1
        });
        await context.SaveChangesAsync();

        var handler = new CreateCustomerCommandHandler(context);

        var dto1 = new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "First Branch",
            ContactPersonName = "Person 1",
            CustomerCode = "CUST-SHARED-01",
            Email = "shared1@customer.com",
            PhoneNo = "+91 9999999993",
            GSTNo = "24AABCN1234F1Z3",
            CreatedBy = 1
        };
        var res1 = await handler.Handle(new CreateCustomerCommand(dto1), CancellationToken.None);
        Assert.True(res1.IsSuccess);

        var dto2 = new CreateCustomerDto
        {
            BranchId = 2,
            BusinessName = "Second Branch",
            ContactPersonName = "Person 2",
            CustomerCode = "CUST-SHARED-01",
            Email = "shared2@customer.com",
            PhoneNo = "+91 9999999994",
            GSTNo = "24AABCN1234F1Z4",
            CreatedBy = 1
        };
        var res2 = await handler.Handle(new CreateCustomerCommand(dto2), CancellationToken.None);

        Assert.True(res2.IsSuccess);
    }

    [Fact]
    public async Task UpdateCustomer_WithValidData_ShouldUpdateSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCustomerCommandHandler(context);
        var updateHandler = new UpdateCustomerCommandHandler(context);

        var createDto = new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "Initial Customer Name",
            ContactPersonName = "Initial Contact",
            CustomerCode = "CUST-UPDATE-01",
            Email = "initial@customer.com",
            PhoneNo = "+91 9999999995",
            GSTNo = "24AABCN1234F1Z5",
            CreatedBy = 1
        };
        var createRes = await createHandler.Handle(new CreateCustomerCommand(createDto), CancellationToken.None);

        var updateDto = new UpdateCustomerDto
        {
            Id = createRes.Data,
            BranchId = 1,
            BusinessName = "Updated Customer Name",
            ContactPersonName = "Updated Contact",
            CustomerCode = "CUST-UPDATE-01",
            Email = "updated@customer.com",
            PhoneNo = "9999999999",
            GSTNo = "24AABCN1234F1Z0",
            IsActive = true,
            UpdatedBy = 1
        };

        var updateRes = await updateHandler.Handle(new UpdateCustomerCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.Customer.FindAsync(createRes.Data);
        Assert.Equal("Updated Customer Name", updated?.BusinessName);
        Assert.Equal("updated@customer.com", updated?.Email);
    }

    [Fact]
    public async Task DeleteCustomer_ShouldSoftDelete()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCustomerCommandHandler(context);
        var deleteHandler = new DeleteCustomerCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateCustomerCommand(new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "To Delete",
            ContactPersonName = "Person",
            CustomerCode = "CUST-DEL-01",
            Email = "del@customer.com",
            PhoneNo = "+91 9999999996",
            GSTNo = "24AABCN1234F1Z6",
            CreatedBy = 1
        }), CancellationToken.None);

        var deleteRes = await deleteHandler.Handle(new DeleteCustomerCommand(createRes.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);
        var item = await context.Customer.FindAsync(createRes.Data);
        Assert.NotNull(item);
        Assert.True(item.IsDelete);
    }

    [Fact]
    public async Task CreateDeliveryAddress_WhenDesignatedDefault_ShouldClearPreviousDefault()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var custHandler = new CreateCustomerCommandHandler(context);
        var addrHandler = new CreateCustomerDeliveryAddressCommandHandler(context);

        var custRes = await custHandler.Handle(new CreateCustomerCommand(new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "Address Test Customer",
            ContactPersonName = "Contact",
            CustomerCode = "CUST-ADDR-01",
            Email = "addr@customer.com",
            PhoneNo = "+91 9999999997",
            GSTNo = "24AABCN1234F1Z7",
            CreatedBy = 1
        }), CancellationToken.None);

        var addr1 = new CreateCustomerDeliveryAddressDto
        {
            BranchId = 1,
            CustomerId = custRes.Data,
            AddressType = "SHIPPING",
            Address = "Address 1",
            City = "Ahmedabad",
            StateId = 1,
            Country = "India",
            Pincode = "380001",
            IsDefault = true,
            CreatedBy = 1
        };
        var addr1Res = await addrHandler.Handle(new CreateCustomerDeliveryAddressCommand(addr1), CancellationToken.None);
        Assert.True(addr1Res.IsSuccess);

        var addr2 = new CreateCustomerDeliveryAddressDto
        {
            BranchId = 1,
            CustomerId = custRes.Data,
            AddressType = "SHIPPING",
            Address = "Address 2",
            City = "Sanand",
            StateId = 1,
            Country = "India",
            Pincode = "382110",
            IsDefault = true,
            CreatedBy = 1
        };
        var addr2Res = await addrHandler.Handle(new CreateCustomerDeliveryAddressCommand(addr2), CancellationToken.None);
        Assert.True(addr2Res.IsSuccess);

        var address1InDb = await context.CustomerDeliveryAddress.FindAsync(addr1Res.Data);
        var address2InDb = await context.CustomerDeliveryAddress.FindAsync(addr2Res.Data);

        Assert.NotNull(address1InDb);
        Assert.NotNull(address2InDb);
        Assert.False(address1InDb.IsDefault);
        Assert.True(address2InDb.IsDefault);
    }
}
