using Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using CustomerEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer;
using SalesOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder;
using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using TechReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;

namespace Arna.Aluminium.Extrusion.Test.Core.SalesOrder.Queries;

public class SalesOrderQueryTests
{
    private async Task<(int CustomerId, int AddressId, int ItemId, int ProfileId, int OrderId)> SeedSalesOrderGraphAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context,
        int branchId = 1,
        int plantId = 1)
    {
        var customer = new CustomerEntity
        {
            BranchId = branchId,
            CustomerCode = "CUST-SO-QRY",
            BusinessName = "Order Query Client",
            ContactPersonName = "Manish Shah",
            IsActive = true,
            CreatedBy = 1
        };
        context.Customer.Add(customer);
        await context.SaveChangesAsync();

        var address = new CustomerDeliveryAddress
        {
            BranchId = branchId,
            CustomerId = customer.Id,
            AddressType = "Shipping",
            Address = "Warehouse 5",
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
            ItemCode = "ITM-SO-01",
            ItemName = "6063 Architectural Tube",
            IsActive = true,
            CreatedBy = 1
        };
        context.ItemMaster.Add(item);
        await context.SaveChangesAsync();

        var profile = new ProfileMasterEntity
        {
            BranchId = branchId,
            ItemId = item.Id,
            ProfileCode = "PRF-SO-01",
            ProfileName = "Tube Profile 50x25",
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);

        var status = new StatusMasterEntity
        {
            BranchId = branchId,
            StatusCode = "SO_DRAFT",
            StatusName = "Draft Order",
            StatusGroup = "SALES_ORDER",
            IsActive = true,
            CreatedBy = 1
        };
        context.StatusMaster.Add(status);
        await context.SaveChangesAsync();

        var order = new SalesOrderEntity
        {
            BranchId = branchId,
            PlantId = plantId,
            CustomerId = customer.Id,
            ShipToAddressId = address.Id,
            OrderNo = "SO-QRY-1001",
            CustomerPONo = "PO-1001",
            OrderDate = DateTime.Today,
            RequiredDeliveryDate = DateTime.Today.AddDays(14),
            StatusId = status.Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1
        };
        context.SalesOrder.Add(order);
        await context.SaveChangesAsync();

        var orderItem = new SalesOrderItem
        {
            SalesOrderId = order.Id,
            LineNo = 1,
            ItemId = item.Id,
            ProfileId = profile.Id,
            RequiredLengthMm = 6000m,
            OrderQuantity = 5000m,
            UomId = 1,
            StatusId = status.Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1
        };
        context.SalesOrderItem.Add(orderItem);
        await context.SaveChangesAsync();

        return (customer.Id, address.Id, item.Id, profile.Id, order.Id);
    }

    [Fact]
    public async Task GetAllSalesOrdersQuery_ShouldReturnOrdersWithCustomerAndPlant()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, _, orderId) = await SeedSalesOrderGraphAsync(context);

        var handler = new GetAllSalesOrdersQueryHandler(context);
        var result = await handler.Handle(new GetAllSalesOrdersQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        var orderDto = result.Find(o => o.Id == orderId);
        Assert.NotNull(orderDto);
        Assert.Equal("SO-QRY-1001", orderDto.OrderNo);
        Assert.Equal("Order Query Client", orderDto.CustomerName);
        Assert.Equal("Ahmedabad Main Works", orderDto.PlantName);
        Assert.Single(orderDto.Items);
        Assert.Equal(5000m, orderDto.Items[0].OrderQuantity);
    }

    [Fact]
    public async Task GetAllSalesOrdersQuery_ShouldFilterByPlant()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedSalesOrderGraphAsync(context, 1, 1);

        // Seed order for already-seeded Plant 2 (Sanand Unit)
        await SeedSalesOrderGraphAsync(context, 1, 2);

        var handler = new GetAllSalesOrdersQueryHandler(context);

        var plant1Orders = await handler.Handle(new GetAllSalesOrdersQuery(1, 1), CancellationToken.None);
        var plant2Orders = await handler.Handle(new GetAllSalesOrdersQuery(1, 2), CancellationToken.None);

        Assert.All(plant1Orders, o => Assert.Equal(1, o.PlantId));
        Assert.All(plant2Orders, o => Assert.Equal(2, o.PlantId));
    }

    [Fact]
    public async Task GetSalesOrderByIdQuery_WhenExists_ShouldReturnOrderWithLinesAndStatuses()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, _, orderId) = await SeedSalesOrderGraphAsync(context);

        var handler = new GetSalesOrderByIdQueryHandler(context);
        var result = await handler.Handle(new GetSalesOrderByIdQuery(orderId), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("SO-QRY-1001", result.OrderNo);
        Assert.Equal("Draft Order", result.StatusName);
        Assert.Single(result.Items);
        Assert.Equal("6063 Architectural Tube", result.Items[0].ItemName);
        Assert.Equal("PRF-SO-01", result.Items[0].ProfileCode);
    }

    [Fact]
    public async Task GetSalesOrderByIdQuery_WhenDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, _, orderId) = await SeedSalesOrderGraphAsync(context);

        var order = await context.SalesOrder.FindAsync(orderId);
        if (order != null)
        {
            order.IsDelete = true;
            await context.SaveChangesAsync();
        }

        var handler = new GetSalesOrderByIdQueryHandler(context);
        var result = await handler.Handle(new GetSalesOrderByIdQuery(orderId), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetPendingTechnicalReviewLinesQuery_ShouldReturnLinesRequiringReview()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, _, orderId) = await SeedSalesOrderGraphAsync(context);

        var handler = new GetPendingTechnicalReviewLinesQueryHandler(context);
        var result = await handler.Handle(new GetPendingTechnicalReviewLinesQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, r => r.OrderNo == "SO-QRY-1001");
        var line = result.Find(r => r.OrderNo == "SO-QRY-1001");
        Assert.NotNull(line);
        Assert.Equal("Order Query Client", line.CustomerName);
        Assert.Equal("PRF-SO-01", line.ProfileCode);
        Assert.Null(line.TechnicalReviewId); // Not reviewed yet -> Pending!
    }

    [Fact]
    public async Task Queries_WhenMultipleReviewsExistForOrderItem_ShouldNotThrowAndTakeLatest()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, _, orderId) = await SeedSalesOrderGraphAsync(context);

        var orderItem = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstAsync(
            context.SalesOrderItem, i => i.SalesOrderId == orderId);

        // Add 2 reviews for the same order item
        var oldReview = new TechReviewEntity
        {
            SalesOrderItemId = orderItem.Id,
            ReviewDate = DateTime.UtcNow.AddDays(-2),
            StatusId = 1,
            TechnicalReport = "First review failed",
            Remarks = "First review failed",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow.AddDays(-2)
        };
        var latestReview = new TechReviewEntity
        {
            SalesOrderItemId = orderItem.Id,
            ReviewDate = DateTime.UtcNow,
            StatusId = 2,
            TechnicalReport = "Tooling manufacturing in progress",
            Remarks = "Tooling manufacturing in progress",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.TechnicalFeasibilityReview.AddRange(oldReview, latestReview);
        await context.SaveChangesAsync();

        // 1. Pending Technical Review Lines query must NOT throw ArgumentException
        var pendingHandler = new GetPendingTechnicalReviewLinesQueryHandler(context);
        var pendingLines = await pendingHandler.Handle(new GetPendingTechnicalReviewLinesQuery(1, 1), CancellationToken.None);
        Assert.NotNull(pendingLines);
        var targetLine = pendingLines.Find(l => l.SalesOrderItemId == orderItem.Id);
        Assert.NotNull(targetLine);
        Assert.Equal(latestReview.Id, targetLine.TechnicalReviewId);

        // 2. Sales Order By Id query must NOT throw ArgumentException
        var orderByIdHandler = new GetSalesOrderByIdQueryHandler(context);
        var orderDto = await orderByIdHandler.Handle(new GetSalesOrderByIdQuery(orderId), CancellationToken.None);
        Assert.NotNull(orderDto);
        var itemDto = orderDto.Items.Find(i => i.Id == orderItem.Id);
        Assert.NotNull(itemDto);
        Assert.Equal(latestReview.Id, itemDto.TechnicalReviewId);

        // 3. All Sales Orders query must NOT throw ArgumentException
        var allOrdersHandler = new GetAllSalesOrdersQueryHandler(context);
        var allOrders = await allOrdersHandler.Handle(new GetAllSalesOrdersQuery(1, 1), CancellationToken.None);
        Assert.NotNull(allOrders);
        var targetOrder = allOrders.Find(o => o.Id == orderId);
        Assert.NotNull(targetOrder);
        var allItemDto = targetOrder.Items.Find(i => i.Id == orderItem.Id);
        Assert.NotNull(allItemDto);
        Assert.Equal(latestReview.Id, allItemDto.TechnicalReviewId);
    }
}
