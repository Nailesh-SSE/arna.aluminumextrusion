using Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using SupplierEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Supplier;

namespace Arna.Aluminium.Extrusion.Test.Core.SupplierTests.Commands;

public class SupplierCommandTests
{
    [Fact]
    public async Task CreateSupplier_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateSupplierCommandHandler(context);

        var dto = new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "SUP-HINDALCO",
            SupplierName = "Hindalco Industries Ltd",
            ContactPerson = "Rajesh Sharma",
            Email = "contact@hindalco.com",
            Phone = "9876543210",
            IsActive = true
        };

        var result = await handler.Handle(new CreateSupplierCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var created = await context.Supplier.FirstOrDefaultAsync(s => s.Id == result.Data);
        Assert.NotNull(created);
        Assert.Equal("SUP-HINDALCO", created.SupplierCode);
        Assert.True(created.IsActive);
        Assert.False(created.IsDelete);
    }

    [Fact]
    public async Task CreateSupplier_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.Supplier.Add(new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-DUP",
            SupplierName = "Original Supplier",
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new CreateSupplierCommandHandler(context);
        var dto = new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "SUP-DUP",
            SupplierName = "Duplicate Supplier",
            IsActive = true
        };

        var result = await handler.Handle(new CreateSupplierCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateSupplier_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var supplier = new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-UPDATE-1",
            SupplierName = "Old Name",
            IsActive = true,
            IsDelete = false
        };
        context.Supplier.Add(supplier);
        await context.SaveChangesAsync();

        var handler = new UpdateSupplierCommandHandler(context);
        var dto = new UpdateSupplierDto
        {
            Id = supplier.Id,
            BranchId = 1,
            SupplierCode = "SUP-UPDATE-1",
            SupplierName = "Updated Vendor Name",
            IsActive = true
        };

        var result = await handler.Handle(new UpdateSupplierCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var updated = await context.Supplier.FirstAsync(s => s.Id == supplier.Id);
        Assert.Equal("Updated Vendor Name", updated.SupplierName);
    }

    [Fact]
    public async Task DeleteSupplier_WhenValid_ShouldSetIsDeleteTrueAndIsActiveFalse()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var supplier = new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-DEL-1",
            SupplierName = "To Be Deleted",
            IsActive = true,
            IsDelete = false
        };
        context.Supplier.Add(supplier);
        await context.SaveChangesAsync();

        var handler = new DeleteSupplierCommandHandler(context);
        var result = await handler.Handle(new DeleteSupplierCommand(supplier.Id, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var deleted = await context.Supplier.FirstAsync(s => s.Id == supplier.Id);
        Assert.True(deleted.IsDelete);
        Assert.False(deleted.IsActive); // MANDATORY RULE
    }

    [Fact]
    public async Task DeleteSupplier_WithAssociatedGoodsReceipts_ShouldBeBlocked()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var supplier = new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-RECEIPT-LOCKED",
            SupplierName = "Locked Vendor",
            IsActive = true,
            IsDelete = false
        };
        context.Supplier.Add(supplier);
        await context.SaveChangesAsync();

        context.GoodsReceipt.Add(new GoodsReceipt
        {
            BranchId = 1,
            PlantId = 1,
            GoodsReceiptNo = "GRN-LOCK-01",
            SupplierId = supplier.Id,
            ReceiptDateTime = System.DateTime.UtcNow,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new DeleteSupplierCommandHandler(context);
        var result = await handler.Handle(new DeleteSupplierCommand(supplier.Id, 1), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("goods receipt records exist", result.Message);
    }
}

