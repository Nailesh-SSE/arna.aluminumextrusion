using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProductionOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProductionOrder;
using ProcessRouteMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.ProductionOrderTests.Commands;

public class ProductionOrderCommandTests
{
    private async Task<(int BranchId, int PlantId, int RouteId, int StatusId, int ReleasedStatusId)> SeedPrerequisitesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var route = new ProcessRouteMasterEntity
        {
            BranchId = 1,
            RouteCode = "ROUTE-PO-1",
            RouteName = "Extrusion Direct Route",
            IsActive = true,
            IsDelete = false
        };
        context.ProcessRouteMaster.Add(route);

        var draftStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "PRODUCTION_ORDER",
            StatusCode = "DRAFT",
            StatusName = "Draft",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(draftStatus);

        var releasedStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "PRODUCTION_ORDER",
            StatusCode = "RELEASED",
            StatusName = "Released",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(releasedStatus);

        await context.SaveChangesAsync();
        return (1, 1, route.Id, draftStatus.Id, releasedStatus.Id);
    }

    [Fact]
    public async Task CreateProductionOrder_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, routeId, statusId, _) = await SeedPrerequisitesAsync(context);

        var handler = new CreateProductionOrderCommandHandler(context);
        var dto = new CreateProductionOrderDto
        {
            BranchId = branchId,
            PlantId = plantId,
            ProductionOrderNo = "PO-UNIT-001",
            OrderType = "MAKE_TO_ORDER",
            StatusId = statusId,
            Items = new List<CreateProductionOrderItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    PlannedQuantity = 1000,
                    UomId = 1,
                    ProcessRouteId = routeId
                }
            }
        };

        var result = await handler.Handle(new CreateProductionOrderCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var order = await context.ProductionOrder.FirstAsync(p => p.Id == result.Data);
        Assert.Equal("PO-UNIT-001", order.ProductionOrderNo);
        var orderItems = await context.ProductionOrderItem.Where(pi => pi.ProductionOrderId == order.Id).ToListAsync();
        Assert.Single(orderItems);
    }

    [Fact]
    public async Task ReleaseProductionOrder_ShouldUpdateStatusAndReleasedByUser()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, routeId, draftStatusId, releasedStatusId) = await SeedPrerequisitesAsync(context);

        var createHandler = new CreateProductionOrderCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = branchId,
            PlantId = plantId,
            ProductionOrderNo = "PO-REL-001",
            StatusId = draftStatusId,
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { LineNo = 1, ItemId = 1, PlannedQuantity = 500, UomId = 1, ProcessRouteId = routeId }
            }
        }), CancellationToken.None);

        var releaseHandler = new ReleaseProductionOrderCommandHandler(context);
        var releaseResult = await releaseHandler.Handle(new ReleaseProductionOrderCommand(createResult.Data, 5), CancellationToken.None);

        Assert.True(releaseResult.IsSuccess);

        var order = await context.ProductionOrder.FirstAsync(p => p.Id == createResult.Data);
        Assert.Equal(releasedStatusId, order.StatusId);
        Assert.Equal(5, order.ReleasedByUserId);
        Assert.NotNull(order.ReleasedOn);
    }

    [Fact]
    public async Task DeleteProductionOrder_WhenDraft_SetsIsDeleteTrueAndIsActiveFalse()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, routeId, statusId, _) = await SeedPrerequisitesAsync(context);

        var createHandler = new CreateProductionOrderCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = branchId,
            PlantId = plantId,
            ProductionOrderNo = "PO-DEL-001",
            StatusId = statusId,
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { LineNo = 1, ItemId = 1, PlannedQuantity = 250, UomId = 1, ProcessRouteId = routeId }
            }
        }), CancellationToken.None);

        var deleteHandler = new DeleteProductionOrderCommandHandler(context);
        var delResult = await deleteHandler.Handle(new DeleteProductionOrderCommand(createResult.Data, 1), CancellationToken.None);

        Assert.True(delResult.IsSuccess);

        var order = await context.ProductionOrder.FirstAsync(p => p.Id == createResult.Data);
        Assert.True(order.IsDelete);
        Assert.False(order.IsActive); // MANDATORY RULE

        var items = await context.ProductionOrderItem.Where(i => i.ProductionOrderId == order.Id).ToListAsync();
        Assert.All(items, i => { Assert.True(i.IsDelete); Assert.False(i.IsActive); });
    }

    [Fact]
    public async Task UpdateProductionOrder_WhenAlreadyCompletedOrCancelled_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, routeId, _, _) = await SeedPrerequisitesAsync(context);

        var completedStatus = new StatusMasterEntity
        {
            BranchId = branchId,
            StatusGroup = "PRODUCTION_ORDER",
            StatusCode = "COMPLETED",
            StatusName = "Completed",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(completedStatus);
        await context.SaveChangesAsync();

        var order = new ProductionOrderEntity
        {
            BranchId = branchId,
            PlantId = plantId,
            ProductionOrderNo = "PO-COMPLETED-LOCK",
            StatusId = completedStatus.Id,
            IsActive = true,
            IsDelete = false
        };
        context.ProductionOrder.Add(order);
        await context.SaveChangesAsync();

        var updateHandler = new UpdateProductionOrderCommandHandler(context);
        var updateResult = await updateHandler.Handle(new UpdateProductionOrderCommand(new UpdateProductionOrderDto
        {
            Id = order.Id,
            BranchId = branchId,
            PlantId = plantId,
            ProductionOrderNo = "PO-COMPLETED-MODIFIED",
            StatusId = completedStatus.Id
        }), CancellationToken.None);

        Assert.False(updateResult.IsSuccess);
        Assert.Contains("Cannot edit a production order that has already been completed or cancelled", updateResult.Message);
    }
}
