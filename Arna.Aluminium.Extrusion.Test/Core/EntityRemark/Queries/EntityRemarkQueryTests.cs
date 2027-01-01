using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.EntityRemark.Queries;

public class EntityRemarkQueryTests
{
    private static async Task<Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder> SeedSalesOrderAsync(Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext ctx, string orderNo)
    {
        var customer = new Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer { BranchId = 1, CustomerCode = $"C-{Guid.NewGuid():N}"[..12], BusinessName = "Test Customer", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        ctx.Customer.Add(customer);
        await ctx.SaveChangesAsync();

        var address = new CustomerDeliveryAddress { BranchId = 1, CustomerId = customer.Id, Address = "Addr 1", City = "Ahmedabad", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        ctx.CustomerDeliveryAddress.Add(address);
        await ctx.SaveChangesAsync();

        var so = new Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder
        {
            BranchId = 1,
            PlantId = 1,
            OrderNo = orderNo,
            CustomerId = customer.Id,
            ShipToAddressId = address.Id,
            OrderDate = DateTime.UtcNow,
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        ctx.SalesOrder.Add(so);
        await ctx.SaveChangesAsync();
        return so;
    }

    [Fact]
    public async Task GetEntityRemarks_ShouldReturnHistoryOrderedForEntityOnly()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var so1 = await SeedSalesOrderAsync(ctx, "SO-Q-1");
        var so2 = await SeedSalesOrderAsync(ctx, "SO-Q-2");

        var h = new CreateEntityRemarkCommandHandler(ctx);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = so1.Id, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "First remark" }), CancellationToken.None)).IsSuccess);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = so1.Id, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "Second remark" }), CancellationToken.None)).IsSuccess);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = so2.Id, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "Other order" }), CancellationToken.None)).IsSuccess);

        var list = await new GetEntityRemarksQueryHandler(ctx).Handle(
            new GetEntityRemarksQuery(ModuleName: RemarkRegistry.Modules.SalesOrder, EntityId: so1.Id, ScopeBranchId: 1, EntityName: RemarkRegistry.Entities.SalesOrder), CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.RemarkText == "First remark");
        Assert.Contains(list, x => x.RemarkText == "Second remark");
        Assert.All(list, x => Assert.Equal("SO-Q-1", x.EntityReferenceNo));
        Assert.All(list, x => Assert.Equal($"/salesorder/view/{so1.Id}", x.ViewUrl));
    }

    [Fact]
    public async Task GetEntityRemarks_ShouldIsolateByEntityName()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        ctx.EntityRemark.AddRange(
            new Domain.Entities.Core.EntityRemark { ModuleName = "SharedMod", EntityName = "EntityA", EntityId = 5, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "For A", RemarkType = "GENERAL", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new Domain.Entities.Core.EntityRemark { ModuleName = "SharedMod", EntityName = "EntityB", EntityId = 5, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "For B", RemarkType = "GENERAL", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );
        await ctx.SaveChangesAsync();

        var onlyA = await new GetEntityRemarksQueryHandler(ctx).Handle(
            new GetEntityRemarksQuery(ModuleName: "SharedMod", EntityId: 5, ScopeBranchId: 1, EntityName: "EntityA"), CancellationToken.None);

        Assert.Single(onlyA);
        Assert.Equal("For A", onlyA[0].RemarkText);
    }

    [Fact]
    public async Task GetPagedEntityRemarks_ShouldFilterByTypeSearchAndFlagDeletedParent()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var so = await SeedSalesOrderAsync(ctx, "SO-DEL-77");
        var h = new CreateEntityRemarkCommandHandler(ctx);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = so.Id, BranchId = 1, PlantId = 1, UserId = 1, RemarkType = RemarkRegistry.Types.Approval, RemarkText = "Approved order" }), CancellationToken.None)).IsSuccess);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = so.Id, BranchId = 1, PlantId = 1, UserId = 1, RemarkType = RemarkRegistry.Types.General, RemarkText = "General note" }), CancellationToken.None)).IsSuccess);

        // Soft-delete the parent SalesOrder
        so.IsDelete = true;
        await ctx.SaveChangesAsync();

        var paged = await new GetPagedEntityRemarksQueryHandler(ctx).Handle(new GetPagedEntityRemarksQuery(
            new PagedQueryRequest(1, 25, SearchTerm: "SO-DEL-77"),
            IsGlobal: true,
            RemarkType: RemarkRegistry.Types.Approval,
            FromDate: DateTime.UtcNow.AddDays(-1),
            ToDate: DateTime.UtcNow.AddDays(1)), CancellationToken.None);

        Assert.Equal(1, paged.TotalCount);
        Assert.Equal("Approved order", paged.Items[0].RemarkText);
        Assert.True(paged.Items[0].IsEntityDeleted);
    }

    [Fact]
    public async Task GetEntityRemarks_WhenNoMatches_ReturnsEmptyList()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var list = await new GetEntityRemarksQueryHandler(ctx).Handle(
            new GetEntityRemarksQuery(ModuleName: RemarkRegistry.Modules.SalesOrder, EntityId: 999999, ScopeBranchId: 1, EntityName: RemarkRegistry.Entities.SalesOrder), CancellationToken.None);
        Assert.Empty(list);
    }
}
