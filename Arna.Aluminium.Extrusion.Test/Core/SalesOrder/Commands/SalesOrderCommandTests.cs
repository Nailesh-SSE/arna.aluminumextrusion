using Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using CustomerEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer;
using SalesOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder;
using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.SalesOrder.Commands;

public class SalesOrderCommandTests
{
    private async Task<(int CustomerId, int AddressId, int ItemId, int ProfileId)> SeedPrerequisitesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context, 
        int branchId = 1)
    {
        var customer = new CustomerEntity
        {
            BranchId = branchId,
            BusinessName = "Test Extrusion Client",
            ContactPersonName = "Amit Kumar",
            CustomerCode = $"CUST-{Guid.NewGuid():N}".Substring(0, 20),
            IsActive = true,
            CreatedBy = 1
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        var address = new CustomerDeliveryAddress
        {
            BranchId = branchId,
            CustomerId = customer.Id,
            AddressType = "SHIPPING",
            Address = "Plot 100",
            City = "Ahmedabad",
            StateId = 1,
            Country = "India",
            Pincode = "380001",
            IsDefault = true,
            IsActive = true,
            CreatedBy = 1
        };
        context.CustomerDeliveryAddress.Add(address);

        var item = new ItemMasterEntity
        {
            BranchId = branchId,
            ItemCode = $"ITM-{Guid.NewGuid():N}".Substring(0, 20),
            ItemName = "6063 Architectural Section",
            IsActive = true,
            CreatedBy = 1
        };
        context.ItemMaster.Add(item);
        await context.SaveChangesAsync();

        var profile = new ProfileMasterEntity
        {
            BranchId = branchId,
            ItemId = item.Id,
            ProfileCode = $"PRF-{Guid.NewGuid():N}".Substring(0, 20),
            ProfileName = "Window Frame Section",
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        return (customer.Id, address.Id, item.Id, profile.Id);
    }

    [Fact]
    public async Task CreateSalesOrder_WithMultipleLines_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (custId, addrId, itemId, profId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateSalesOrderCommandHandler(context);
        var dto = new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = custId,
            ShipToAddressId = addrId,
            OrderNo = "SO-2026-MULTI-01",
            CustomerPONo = "PO-APEX-101",
            OrderDate = DateTime.Today,
            RequiredDeliveryDate = DateTime.Today.AddDays(20),
            StatusId = 1,
            CreatedBy = 1,
            Items = new List<CreateSalesOrderItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = itemId,
                    ProfileId = profId,
                    OrderQuantity = 2500m,
                    UomId = 1,
                    RequiredLengthMm = 6000m
                },
                new()
                {
                    LineNo = 2,
                    ItemId = itemId,
                    ProfileId = profId,
                    OrderQuantity = 1000m,
                    UomId = 1,
                    RequiredLengthMm = 5500m
                }
            }
        };

        var result = await handler.Handle(new CreateSalesOrderCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.SalesOrder.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("SO-2026-MULTI-01", saved.OrderNo);

        var items = await context.SalesOrderItem.Where(i => i.SalesOrderId == result.Data).ToListAsync();
        Assert.Equal(2, items.Count);
        Assert.Equal(2500m, items.First(i => i.LineNo == 1).OrderQuantity);
        Assert.Equal(1000m, items.First(i => i.LineNo == 2).OrderQuantity);
    }

    [Fact]
    public async Task CreateSalesOrder_WithDuplicateLineNumbers_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (custId, addrId, itemId, profId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateSalesOrderCommandHandler(context);
        var dto = new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = custId,
            ShipToAddressId = addrId,
            OrderNo = "SO-DUP-LINES",
            OrderDate = DateTime.Today,
            Items = new List<CreateSalesOrderItemDto>
            {
                new() { LineNo = 1, ItemId = itemId, OrderQuantity = 100m, UomId = 1 },
                new() { LineNo = 1, ItemId = itemId, OrderQuantity = 200m, UomId = 1 } // Duplicate line 1!
            }
        };

        var result = await handler.Handle(new CreateSalesOrderCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate line numbers", result.Message);
    }

    [Fact]
    public async Task CreateSalesOrder_WithAddressBelongingToDifferentCustomer_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (cust1Id, addr1Id, itemId, profId) = await SeedPrerequisitesAsync(context);

        // Seed a second customer
        var cust2 = new CustomerEntity
        {
            BranchId = 1,
            BusinessName = "Other Customer",
            ContactPersonName = "Other Person",
            CustomerCode = "CUST-OTHER-99",
            CreatedBy = 1
        };
        context.Customer.Add(cust2);
        await context.SaveChangesAsync();

        var handler = new CreateSalesOrderCommandHandler(context);
        var dto = new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = cust2.Id, // Customer 2
            ShipToAddressId = addr1Id, // Address belongs to Customer 1!
            OrderNo = "SO-MISMATCH-ADDR",
            OrderDate = DateTime.Today,
            Items = new List<CreateSalesOrderItemDto>
            {
                new() { LineNo = 1, ItemId = itemId, OrderQuantity = 500m, UomId = 1 }
            }
        };

        var result = await handler.Handle(new CreateSalesOrderCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("does not belong to the selected customer", result.Message);
    }

    [Fact]
    public async Task CreateSalesOrder_WithDuplicateOrderNoWithinSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (custId, addrId, itemId, profId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateSalesOrderCommandHandler(context);
        var dto1 = new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = custId,
            ShipToAddressId = addrId,
            OrderNo = "SO-UNIQUE-01",
            OrderDate = DateTime.Today,
            Items = new List<CreateSalesOrderItemDto>
            {
                new() { LineNo = 1, ItemId = itemId, OrderQuantity = 100m, UomId = 1 }
            }
        };
        await handler.Handle(new CreateSalesOrderCommand(dto1), CancellationToken.None);

        var dto2 = new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = custId,
            ShipToAddressId = addrId,
            OrderNo = "SO-UNIQUE-01", // Duplicate!
            OrderDate = DateTime.Today,
            Items = new List<CreateSalesOrderItemDto>
            {
                new() { LineNo = 1, ItemId = itemId, OrderQuantity = 200m, UomId = 1 }
            }
        };
        var result = await handler.Handle(new CreateSalesOrderCommand(dto2), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
